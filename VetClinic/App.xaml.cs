using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace VetClinic
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // За замовчуванням WPF форматує числа й дати як en-US.
            // Встановлюємо мову системи, щоб у таблицях були, наприклад, «5,4» та «1 550,00».
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            base.OnStartup(e);
        }
    }
}
