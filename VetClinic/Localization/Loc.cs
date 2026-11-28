using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;

namespace VetClinic.Localization
{
    /// <summary>
    /// Access to the localized interface strings stored in Resources/Strings.resx
    /// (English, default) and Resources/Strings.uk.resx (Ukrainian).
    /// </summary>
    public static class Loc
    {
        private static readonly ResourceManager Resources =
            new ResourceManager("VetClinic.Resources.Strings", typeof(Loc).Assembly);

        /// <summary>Returns the string for the current interface language (or the key itself if it is missing).</summary>
        public static string Get(string key) =>
            Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

        /// <summary>Returns a formatted string, for example Format("Confirm_DeletePet", pet.Name).</summary>
        public static string Format(string key, params object[] args) =>
            string.Format(CultureInfo.CurrentCulture, Get(key), args);

        /// <summary>Resource key of an enum value, for example "Species_Cat".</summary>
        public static string EnumKey<T>(T value) where T : struct, Enum => $"{typeof(T).Name}_{value}";

        /// <summary>Localized name of an enum value.</summary>
        public static string EnumText<T>(T value) where T : struct, Enum => Get(EnumKey(value));

        /// <summary>All values of an enum with their localized names (for combo boxes).</summary>
        public static List<KeyValuePair<T, string>> EnumItems<T>() where T : struct, Enum =>
            Enum.GetValues<T>().Select(v => new KeyValuePair<T, string>(v, EnumText(v))).ToList();

        /// <summary>Checks whether the text equals the translation of the key in any supported language.</summary>
        public static bool IsAnyTranslationOf(string key, string text) =>
            LanguageManager.Supported.Any(lang =>
                string.Equals(Resources.GetString(key, new CultureInfo(lang.Code)), text,
                              StringComparison.CurrentCultureIgnoreCase));
    }
}
