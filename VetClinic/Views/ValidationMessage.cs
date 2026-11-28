using System.Windows;
using VetClinic.Localization;

namespace VetClinic.Views
{
    /// <summary>Shows an input validation error and moves the focus to the wrong field.</summary>
    internal static class ValidationMessage
    {
        public static void Show(Window owner, string messageKey, UIElement field)
        {
            MessageBox.Show(owner, Loc.Get(messageKey), Loc.Get("Title_Validation"),
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            field.Focus();
        }
    }
}
