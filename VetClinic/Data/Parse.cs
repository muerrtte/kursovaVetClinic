using System.Globalization;

namespace VetClinic.Data
{
    /// <summary>Розбір чисел, введених як з комою, так і з крапкою.</summary>
    public static class Parse
    {
        public static bool TryDecimal(string s, out decimal value) =>
            decimal.TryParse(Normalize(s), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

        public static bool TryDouble(string s, out double value) =>
            double.TryParse(Normalize(s), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

        private static string Normalize(string s) => (s ?? "").Trim().Replace(" ", "").Replace(',', '.');
    }
}
