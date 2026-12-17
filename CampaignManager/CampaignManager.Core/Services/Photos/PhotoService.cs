using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SkiaSharp;

namespace CampaignManager.Core.Services.Photos
{
    // How an upload is made safe:
    // 1. Size cap, enforced while reading (the declared Length is not trusted).
    // 2. The real format is detected from the file's bytes; only JPEG, PNG and WebP pass.
    //    File name, extension and Content-Type are checked too, but never relied on.
    // 3. Dimensions are read from the header before decoding, so a small file that
    //    decompresses into a huge bitmap (a "decompression bomb") is refused cheaply.
    // 4. The image is fully decoded and a brand-new WebP file is drawn from the pixels.
    //    Nothing of the original file survives: no appended payloads, no polyglot tricks,
    //    no metadata (EXIF can contain the GPS location of the photo).
    // 5. The stored name is a random GUID; the user's file name is never used on disk.
    public class PhotoService : IPhotoService
    {
        // 5 MB: plenty for a phone photo, small enough to keep uploads and decoding cheap.
        public const long MaxFileBytes = 5 * 1024 * 1024;

        // Larger inputs are refused before decoding (a 4096x4096 RGBA bitmap is ~64 MB in memory).
        public const int MaxInputDimension = 4096;

        private const int ProfilePictureMaxSide = 512;
        private const int CharacterPortraitMaxSide = 1024;
        private const int WebpQuality = 85;
        private const string StoredExtension = ".webp";

        private const string InvalidImage = "The file is not a valid JPEG, PNG or WebP image.";

        private static readonly HashSet<SKEncodedImageFormat> AllowedFormats =
            [SKEncodedImageFormat.Jpeg, SKEncodedImageFormat.Png, SKEncodedImageFormat.Webp];

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

        private static readonly HashSet<string> AllowedContentTypes =
            new(StringComparer.OrdinalIgnoreCase) { "image/jpeg", "image/png", "image/webp" };

        private readonly PhotoStorageOptions options;
        private readonly ILogger<PhotoService> logger;

        public PhotoService(IOptions<PhotoStorageOptions> options, ILogger<PhotoService> logger)
        {
            this.options = options.Value;
            this.logger = logger;
        }

        public async Task<ServiceResult<string>> SaveAsync(IFormFile file, PhotoKind kind)
        {
            if (file == null || file.Length == 0)
            {
                return ServiceResult<string>.Invalid("No file was uploaded.");
            }

            if (file.Length > MaxFileBytes)
            {
                return ServiceResult<string>.Invalid(TooLargeMessage());
            }

            if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName))
                || !AllowedContentTypes.Contains(file.ContentType))
            {
                return ServiceResult<string>.Invalid(InvalidImage);
            }

            using MemoryStream buffer = new MemoryStream();
            await using (Stream upload = file.OpenReadStream())
            {
                if (!await CopyWithLimitAsync(upload, buffer, MaxFileBytes))
                {
                    return ServiceResult<string>.Invalid(TooLargeMessage());
                }
            }

            ServiceResult<byte[]> encoded = ReEncode(buffer.ToArray(), MaxSideFor(kind));
            if (!encoded.Succeeded)
            {
                logger.LogInformation("Rejected photo upload {FileName}: {Reason}", file.FileName, encoded.Errors[0]);
                return ServiceResult<string>.Invalid(encoded.Errors.ToArray());
            }

            string folder = FolderFor(kind);
            string fileName = Guid.NewGuid().ToString("N") + StoredExtension;
            string directory = Path.Combine(options.RootPath, folder);

            Directory.CreateDirectory(directory);
            await File.WriteAllBytesAsync(Path.Combine(directory, fileName), encoded.Value!);

            return ServiceResult<string>.Success($"{options.RequestPath}/{folder}/{fileName}");
        }

        public void Delete(string? url)
        {
            string? fullPath = ToStoredPath(url);
            if (fullPath == null)
            {
                return;
            }

            try
            {
                File.Delete(fullPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // A leftover file is harmless; the caller's operation should still succeed.
                logger.LogWarning(ex, "Could not delete photo {Path}.", fullPath);
            }
        }

        // Decodes the upload and draws it into a new, upright, scaled-down WebP image.
        private static ServiceResult<byte[]> ReEncode(byte[] bytes, int maxSide)
        {
            using SKData data = SKData.CreateCopy(bytes);
            using SKCodec? codec = SKCodec.Create(data);

            if (codec == null || !AllowedFormats.Contains(codec.EncodedFormat))
            {
                return ServiceResult<byte[]>.Invalid(InvalidImage);
            }

            // Header only: nothing has been decoded yet.
            int width = codec.Info.Width;
            int height = codec.Info.Height;

            if (width <= 0 || height <= 0 || width > MaxInputDimension || height > MaxInputDimension)
            {
                return ServiceResult<byte[]>.Invalid(
                    $"The image may be at most {MaxInputDimension}x{MaxInputDimension} pixels.");
            }

            SKImageInfo decodeInfo = new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
            using SKBitmap decoded = new SKBitmap(decodeInfo);

            // Animated PNG/WebP: only the first frame is decoded.
            // IncompleteInput (a truncated file) is refused as well.
            if (codec.GetPixels(decodeInfo, decoded.GetPixels()) != SKCodecResult.Success)
            {
                return ServiceResult<byte[]>.Invalid(InvalidImage);
            }

            // Phone photos are often stored sideways with an EXIF "orientation" flag.
            // The flag is dropped with the metadata, so the rotation is applied to the pixels.
            SKEncodedOrigin origin = codec.EncodedOrigin;
            bool swapsSides = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
                or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;

            int uprightWidth = swapsSides ? height : width;
            int uprightHeight = swapsSides ? width : height;

            float scale = Math.Min(1f, (float)maxSide / Math.Max(uprightWidth, uprightHeight));
            int targetWidth = Math.Max(1, (int)Math.Round(uprightWidth * scale));
            int targetHeight = Math.Max(1, (int)Math.Round(uprightHeight * scale));

            SKImageInfo targetInfo = new SKImageInfo(targetWidth, targetHeight, SKColorType.Rgba8888, SKAlphaType.Premul);
            using SKSurface surface = SKSurface.Create(targetInfo);
            if (surface == null)
            {
                return ServiceResult<byte[]>.Invalid(InvalidImage);
            }

            SKCanvas canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);
            canvas.SetMatrix(SKMatrix.Concat(SKMatrix.CreateScale(scale, scale), OrientationMatrix(origin, width, height)));

            using SKImage source = SKImage.FromBitmap(decoded);
            canvas.DrawImage(source, 0, 0, new SKSamplingOptions(SKCubicResampler.Mitchell));
            canvas.Flush();

            using SKImage result = surface.Snapshot();
            using SKData? webp = result.Encode(SKEncodedImageFormat.Webp, WebpQuality);

            return webp == null
                ? ServiceResult<byte[]>.Invalid(InvalidImage)
                : ServiceResult<byte[]>.Success(webp.ToArray());
        }

        // Maps the stored (w x h) pixels onto the upright image, per EXIF orientation 1-8.
        private static SKMatrix OrientationMatrix(SKEncodedOrigin origin, int w, int h) => origin switch
        {
            // mirror horizontally
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
            // rotate 180
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
            // mirror vertically
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
            // transpose
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            // rotate 90 clockwise
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, h, 1, 0, 0, 0, 0, 1),
            // transverse
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, h, -1, 0, w, 0, 0, 1),
            // rotate 90 counter-clockwise
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, w, 0, 0, 1),
            _ => SKMatrix.Identity
        };

        // Maps one of our URLs back to its file, or null for anything that is not ours.
        private string? ToStoredPath(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            string prefix = options.RequestPath.TrimEnd('/') + "/";
            if (!url.StartsWith(prefix, StringComparison.Ordinal))
            {
                return null;
            }

            string[] parts = url[prefix.Length..].Split('/');
            if (parts.Length != 2
                || !Enum.GetValues<PhotoKind>().Select(FolderFor).Contains(parts[0])
                || !IsStoredFileName(parts[1]))
            {
                return null;
            }

            string root = Path.GetFullPath(options.RootPath);
            string fullPath = Path.GetFullPath(Path.Combine(root, parts[0], parts[1]));

            // Belt and braces against path traversal, although the checks above already exclude it.
            return fullPath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                ? fullPath
                : null;
        }

        private static async Task<bool> CopyWithLimitAsync(Stream source, Stream destination, long limit)
        {
            byte[] chunk = new byte[81920];
            long total = 0;
            int read;

            while ((read = await source.ReadAsync(chunk)) > 0)
            {
                total += read;
                if (total > limit)
                {
                    return false;
                }

                await destination.WriteAsync(chunk.AsMemory(0, read));
            }

            return true;
        }

        // Only names this service creates: 32 hex chars + .webp
        private static bool IsStoredFileName(string name) =>
            name.Length == 32 + StoredExtension.Length
            && name.EndsWith(StoredExtension, StringComparison.Ordinal)
            && Guid.TryParseExact(name[..32], "N", out _);

        private static string FolderFor(PhotoKind kind) => kind switch
        {
            PhotoKind.ProfilePicture => "profiles",
            PhotoKind.CharacterPortrait => "portraits",
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        private static int MaxSideFor(PhotoKind kind) => kind switch
        {
            PhotoKind.ProfilePicture => ProfilePictureMaxSide,
            PhotoKind.CharacterPortrait => CharacterPortraitMaxSide,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        private static string TooLargeMessage() =>
            $"The image may be at most {MaxFileBytes / (1024 * 1024)} MB.";
    }
}
