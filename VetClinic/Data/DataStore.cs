using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using VetClinic.Models;

namespace VetClinic.Data
{
    /// <summary>Loads and saves the clinic data in a JSON file.</summary>
    public static class DataStore
    {
        public static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VetClinic");

        public static string FilePath => Path.Combine(Folder, "data.json");

        public static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            // keeps Cyrillic text, "+" and apostrophes readable (no \u escapes)
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters =
            {
                new LenientEnumConverter<Species>(),
                new LenientEnumConverter<Sex>()
            }
        };

        /// <summary>Loads the data. If the file does not exist yet, creates demo data.</summary>
        public static ClinicData Load()
        {
            ClinicData data;
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                data = JsonSerializer.Deserialize<ClinicData>(json, Options) ?? new ClinicData();
            }
            else
            {
                data = SeedData.Create();
                Save(data);
            }

            data.LinkReferences();
            return data;
        }

        public static void Save(ClinicData data)
        {
            Directory.CreateDirectory(Folder);
            // write to a temporary file first, so a failure cannot corrupt the existing data
            string tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(data, Options));
            File.Copy(tempPath, FilePath, true);
            File.Delete(tempPath);
        }

        /// <summary>Keeps a copy of a file that could not be read, so the data is not lost.</summary>
        public static string BackupBrokenFile()
        {
            string backupPath = Path.Combine(Folder, $"data_broken_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            File.Copy(FilePath, backupPath, true);
            return backupPath;
        }
    }
}
