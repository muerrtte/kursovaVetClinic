using System.Linq;
using System.Windows;
using VetClinic.Models;

namespace VetClinic.Views
{
    public partial class ClientWindow : Window
    {
        private readonly Client _client;

        public ClientWindow(Client client)
        {
            InitializeComponent();
            _client = client;
            Title = client.Id == 0 ? "Новий власник" : "Редагування власника";

            NameBox.Text = client.FullName;
            PhoneBox.Text = client.Phone;
            AddressBox.Text = client.Address;
            EmailBox.Text = client.Email;

            Loaded += (s, e) => NameBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string email = EmailBox.Text.Trim();

            if (name.Length == 0) { Error("Вкажіть ПІБ власника.", NameBox); return; }

            int digits = phone.Count(char.IsDigit);
            if (digits < 7 || phone.Any(ch => !(char.IsDigit(ch) || "+-() ".Contains(ch))))
            {
                Error("Вкажіть коректний номер телефону (цифри, а також + - ( ) і пробіли).", PhoneBox);
                return;
            }

            if (email.Length > 0 && (!email.Contains('@') || email.StartsWith("@") || email.EndsWith("@")))
            {
                Error("E-mail має неправильний формат.", EmailBox);
                return;
            }

            _client.FullName = name;
            _client.Phone = phone;
            _client.Address = AddressBox.Text.Trim();
            _client.Email = email;
            DialogResult = true;
        }

        private void Error(string text, UIElement focus)
        {
            MessageBox.Show(this, text, "Перевірка даних", MessageBoxButton.OK, MessageBoxImage.Warning);
            focus.Focus();
        }
    }
}
