using System.Linq;
using System.Windows;
using VetClinic.Localization;
using VetClinic.Models;

namespace VetClinic.Views
{
    /// <summary>Dialog for adding and editing a pet owner.</summary>
    public partial class ClientWindow : Window
    {
        private const int MinPhoneDigits = 7;
        private const string AllowedPhoneSymbols = "+-() ";

        private readonly Client _client;

        public ClientWindow(Client client)
        {
            InitializeComponent();
            _client = client;
            Title = Loc.Get(client.Id == 0 ? "Title_ClientNew" : "Title_ClientEdit");

            FullNameTextBox.Text = client.FullName;
            PhoneTextBox.Text = client.Phone;
            AddressTextBox.Text = client.Address;
            EmailTextBox.Text = client.Email;

            Loaded += (s, e) => FullNameTextBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            if (fullName.Length == 0)
            {
                ValidationMessage.Show(this, "Error_FullNameRequired", FullNameTextBox);
                return;
            }

            bool phoneValid = phone.Count(char.IsDigit) >= MinPhoneDigits &&
                              phone.All(ch => char.IsDigit(ch) || AllowedPhoneSymbols.Contains(ch));
            if (!phoneValid)
            {
                ValidationMessage.Show(this, "Error_PhoneInvalid", PhoneTextBox);
                return;
            }

            bool emailValid = email.Length == 0 ||
                              (email.Contains('@') && !email.StartsWith("@") && !email.EndsWith("@"));
            if (!emailValid)
            {
                ValidationMessage.Show(this, "Error_EmailInvalid", EmailTextBox);
                return;
            }

            _client.FullName = fullName;
            _client.Phone = phone;
            _client.Address = AddressTextBox.Text.Trim();
            _client.Email = email;
            DialogResult = true;
        }
    }
}
