using System.Globalization;

namespace VetClinic.Data
{
    /// <summary>Parses numbers typed either with a comma or with a dot as the decimal separator.</summary>
    public static class NumberParser
    {
        public static bool TryParseDecimal(string text, out decimal value) =>
            decimal.TryParse(Normalize(text), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

        public static bool TryParseDouble(string text, out double value) =>
            double.TryParse(Normalize(text), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

        private static string Normalize(string text) =>
            (text ?? "").Trim().Replace(" ", "").Replace(',', '.');
    }
}
