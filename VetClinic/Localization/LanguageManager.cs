using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using VetClinic.Data;

namespace VetClinic.Localization
{
    /// <summary>An interface language: culture code and its name in that language.</summary>
    public class Language
    {
        public Language(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public string Code { get; }
        public string Name { get; }

        public override string ToString() => Name;
    }

    /// <summary>Selects the interface language and remembers the choice in the settings.</summary>
    public static class LanguageManager
    {
        public static IReadOnlyList<Language> Supported { get; } = new[]
        {
            new Language("uk", "Українська"),
            new Language("en", "English")
        };

        public static Language Current { get; private set; } = Supported[0];

        /// <summary>Raised after the language has been changed; the windows must be recreated.</summary>
        public static event Action LanguageChanged;

        /// <summary>Applies the language saved in the settings (called once at startup).</summary>
        public static void ApplySaved() => Apply(SettingsStore.Load().Language);

        /// <summary>Switches the interface to another language and saves the choice.</summary>
        public static void Change(Language language)
        {
            if (language == null || language.Code == Current.Code) return;
            Apply(language.Code);
            SettingsStore.Save(new AppSettings { Language = language.Code });
            LanguageChanged?.Invoke();
        }

        private static void Apply(string code)
        {
            Current = Supported.FirstOrDefault(l => l.Code == code) ?? Supported[0];
            var culture = new CultureInfo(Current.Code);
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}
