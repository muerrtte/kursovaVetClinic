using System;
using System.Globalization;
using System.Windows.Data;
using VetClinic.Localization;

namespace VetClinic.Converters
{
    /// <summary>Formats an age in months as text, for example "2 р. 3 міс." or "2 y. 3 mo.".</summary>
    public class AgeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int months ? Format(months) : Loc.Get("Age_Unknown");

        public static string Format(int totalMonths)
        {
            int years = totalMonths / 12, months = totalMonths % 12;
            if (years == 0) return Loc.Format("Age_Months", months);
            return months == 0 ? Loc.Format("Age_Years", years) : Loc.Format("Age_YearsMonths", years, months);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
