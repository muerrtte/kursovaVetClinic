using System;
using System.Globalization;
using System.Windows.Data;
using VetClinic.Localization;

namespace VetClinic.Converters
{
    /// <summary>Shows an enum value (Species, Sex) as localized text in the tables.</summary>
    public class EnumTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is Enum e ? Loc.Get($"{e.GetType().Name}_{e}") : "";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
