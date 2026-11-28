using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using VetClinic.Localization;

namespace VetClinic
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // By default WPF formats numbers and dates as en-US.
            // Use the regional settings of the system instead (e.g. "5,4" and "1 550,00").
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            LanguageManager.ApplySaved();
            LanguageManager.LanguageChanged += RecreateMainWindow;

            MainWindow = new MainWindow();
            MainWindow.Show();
        }

        /// <summary>
        /// The texts are taken from the resources when a window is created,
        /// so after switching the language the main window is opened again.
        /// </summary>
        private void RecreateMainWindow()
        {
            Dispatcher.BeginInvoke(() =>
            {
                Window oldWindow = MainWindow;
                var newWindow = new MainWindow();
                if (oldWindow != null)
                {
                    newWindow.WindowState = oldWindow.WindowState;
                    newWindow.Left = oldWindow.Left;
                    newWindow.Top = oldWindow.Top;
                }
                MainWindow = newWindow;
                newWindow.Show();
                oldWindow?.Close();
            });
        }
    }
}
