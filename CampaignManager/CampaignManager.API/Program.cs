using CampaignManager.Core.Services;
using CampaignManager.Core.Services.Contracts;
using CampaignManager.Core.Services.Photos;
using CampaignManager.Infrastructure.Data;
using CampaignManager.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace CampaignManager.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services
                .AddIdentity<User, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;                            // JavaScript can't read it
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;   // HTTPS only
                options.Cookie.SameSite = SameSiteMode.Strict;             // not sent from other sites (CSRF)

                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IArchetypeService, ArchetypeService>();
            builder.Services.AddScoped<ICampaignTagService, CampaignTagService>();
            builder.Services.AddScoped<ICharacterService, CharacterService>();
            builder.Services.AddScoped<ICampaignMemberSnapshotService, CampaignMemberSnapshotService>();
            builder.Services.AddScoped<ICampaignMembershipService, CampaignMembershipService>();
            builder.Services.AddScoped<ICampaignService, CampaignService>();
            builder.Services.AddScoped<ICampaignApplicationService, CampaignApplicationService>();
            builder.Services.AddScoped<ICampaignInvitationService, CampaignInvitationService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IPhotoService, PhotoService>();

            // Uploaded photos: outside wwwroot and the source tree, served read-only under /uploads.
            string uploadsRoot = Path.Combine(builder.Environment.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploadsRoot);

            builder.Services.Configure<PhotoStorageOptions>(options =>
            {
                options.RootPath = uploadsRoot;
                options.RequestPath = "/uploads";
            });

            // Photos are the only multipart uploads; anything much bigger is refused before it is buffered.
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = PhotoService.MaxFileBytes + 64 * 1024;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsRoot),
                RequestPath = "/uploads",
                OnPrepareResponse = ctx =>
                {
                    // The browser must treat the file as an image and nothing else.
                    ctx.Context.Response.Headers.XContentTypeOptions = "nosniff";
                    ctx.Context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; sandbox";
                }
            });

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
