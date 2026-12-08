using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CampaignManager.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Reads seed data from the JSON files in Data/Jsons/Seeding.
    /// The files are embedded in this assembly, so they are found both at design time
    /// (dotnet ef) and at runtime, no matter which project is the startup project.
    /// </summary>
    public static class SeedDataLoader
    {
        private const string SeedingFolder = ".Data.Jsons.Seeding.";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static IEnumerable<T> Load<T>(string fileName)
        {
            Assembly assembly = typeof(SeedDataLoader).Assembly;

            string resourceName = assembly
                .GetManifestResourceNames()
                .SingleOrDefault(n => n.EndsWith(SeedingFolder + fileName, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Seed file '{fileName}' was not found as an embedded resource.");

            using Stream stream = assembly.GetManifestResourceStream(resourceName)!;

            return JsonSerializer.Deserialize<List<T>>(stream, JsonOptions)
                ?? throw new InvalidOperationException($"Seed file '{fileName}' is empty or invalid.");
        }
    }
}
