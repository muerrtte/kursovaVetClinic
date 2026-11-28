using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace VetClinic.Data
{
    /// <summary>Завантаження та збереження даних у JSON-файл.</summary>
    public static class DataStore
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VetClinic");

        public static string FilePath => Path.Combine(Folder, "data.json");

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            // щоб кирилиця, «+» та апостроф у файлі були читабельними (без \u-кодів)
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>Завантажує дані. Якщо файлу ще немає — створює демонстраційні дані.</summary>
        public static ClinicData Load()
        {
            if (!File.Exists(FilePath))
            {
                var seed = SeedData.Create();
                Save(seed);
                return seed;
            }

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<ClinicData>(json, Options) ?? new ClinicData();
        }

        public static void Save(ClinicData data)
        {
            Directory.CreateDirectory(Folder);
            // спочатку пишемо у тимчасовий файл, щоб не пошкодити дані при збої
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(data, Options));
            File.Copy(tmp, FilePath, true);
            File.Delete(tmp);
        }

        /// <summary>Зберігає копію пошкодженого файлу, щоб не втратити дані.</summary>
        public static string BackupBrokenFile()
        {
            string backup = Path.Combine(Folder, $"data_broken_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            File.Copy(FilePath, backup, true);
            return backup;
        }
    }
}
