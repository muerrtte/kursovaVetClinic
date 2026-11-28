using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Views
{
    public partial class PetWindow : Window
    {
        private static readonly string[] SpeciesList =
            { "Собака", "Кіт", "Птах", "Гризун", "Кролик", "Рептилія", "Риба", "Інше" };

        private static readonly string[] SexList = { "Самець", "Самка" };

        private readonly Pet _pet;

        public PetWindow(Pet pet, IEnumerable<Client> clients)
        {
            InitializeComponent();
            _pet = pet;
            Title = pet.Id == 0 ? "Нова тварина" : "Редагування тварини";

            SpeciesBox.ItemsSource = SpeciesList;
            SexBox.ItemsSource = SexList;
            ClientBox.ItemsSource = clients.OrderBy(c => c.FullName).ToList();

            NameBox.Text = pet.Name;
            SpeciesBox.Text = pet.Species;
            BreedBox.Text = pet.Breed;
            SexBox.SelectedItem = pet.Sex;
            BirthBox.SelectedDate = pet.BirthDate;
            WeightBox.Text = pet.Weight > 0 ? pet.Weight.ToString("0.###") : "";
            ClientBox.SelectedItem = pet.Client;
            NotesBox.Text = pet.Notes;

            Loaded += (s, e) => NameBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string species = SpeciesBox.Text.Trim();

            if (name.Length == 0) { Error("Вкажіть кличку тварини.", NameBox); return; }
            if (species.Length == 0) { Error("Вкажіть вид тварини.", SpeciesBox); return; }

            if (BirthBox.SelectedDate > DateTime.Today)
            {
                Error("Дата народження не може бути в майбутньому.", BirthBox);
                return;
            }

            double weight = 0;
            if (WeightBox.Text.Trim().Length > 0 &&
                (!Parse.TryDouble(WeightBox.Text, out weight) || weight < 0 || weight > 2000))
            {
                Error("Вага має бути числом від 0 до 2000 кг.", WeightBox);
                return;
            }

            if (!(ClientBox.SelectedItem is Client client))
            {
                Error("Оберіть власника тварини.", ClientBox);
                return;
            }

            _pet.Name = name;
            _pet.Species = species;
            _pet.Breed = BreedBox.Text.Trim();
            _pet.Sex = SexBox.SelectedItem as string ?? "";
            _pet.BirthDate = BirthBox.SelectedDate;
            _pet.Weight = weight;
            _pet.Client = client;
            _pet.ClientId = client.Id;
            _pet.Notes = NotesBox.Text.Trim();
            DialogResult = true;
        }

        private void Error(string text, UIElement focus)
        {
            MessageBox.Show(this, text, "Перевірка даних", MessageBoxButton.OK, MessageBoxImage.Warning);
            focus.Focus();
        }
    }
}
