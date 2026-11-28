using System.IO;
using System.Text.Json;

namespace VetClinic.Data
{
    /// <summary>User settings of the application.</summary>
    public class AppSettings
    {
        /// <summary>Interface language code, for example "uk" or "en".</summary>
        public string Language { get; set; } = "uk";
    }

    /// <summary>Loads and saves <see cref="AppSettings"/> in settings.json next to the data file.</summary>
    public static class SettingsStore
    {
        private static string FilePath => Path.Combine(DataStore.Folder, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                    return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
            }
            catch (JsonException)
            {
                // a broken settings file is not critical: fall back to the defaults
            }
            return new AppSettings();
        }

        public static void Save(AppSettings settings)
        {
            Directory.CreateDirectory(DataStore.Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, DataStore.Options));
        }
    }
}
