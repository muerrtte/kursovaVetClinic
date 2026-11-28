using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetClinic.Localization;

namespace VetClinic.Data
{
    /// <summary>
    /// Writes an enum as its name ("Cat", "Male").
    /// When reading it also accepts a number or a localized name ("Кіт", "Самець"),
    /// so data files created by version 1.0 can still be opened.
    /// </summary>
    public class LenientEnumConverter<T> : JsonConverter<T> where T : struct, Enum
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                T fromNumber = reader.TryGetInt32(out int number) ? (T)Enum.ToObject(typeof(T), number) : default;
                return Enum.IsDefined(fromNumber) ? fromNumber : default;
            }

            string text = reader.GetString()?.Trim() ?? "";
            // Enum.TryParse also accepts digits ("7"), so the result is checked with IsDefined
            if (Enum.TryParse(text, true, out T value) && Enum.IsDefined(value))
                return value;

            foreach (T candidate in Enum.GetValues<T>())
                if (Loc.IsAnyTranslationOf(Loc.EnumKey(candidate), text))
                    return candidate;

            return default;
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString());
    }
}
