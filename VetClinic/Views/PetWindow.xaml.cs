using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using VetClinic.Data;
using VetClinic.Localization;
using VetClinic.Models;

namespace VetClinic.Views
{
    /// <summary>Dialog for adding and editing a pet.</summary>
    public partial class PetWindow : Window
    {
        private const double MaxWeightKg = 2000;

        private readonly Pet _pet;

        public PetWindow(Pet pet, IEnumerable<Client> clients, Client defaultOwner = null)
        {
            InitializeComponent();
            _pet = pet;
            bool isNew = pet.Id == 0;
            Title = Loc.Get(isNew ? "Title_PetNew" : "Title_PetEdit");

            SpeciesComboBox.ItemsSource = Loc.EnumItems<Species>();
            SexComboBox.ItemsSource = Loc.EnumItems<Sex>();
            OwnerComboBox.ItemsSource = clients.OrderBy(c => c.FullName).ToList();

            NameTextBox.Text = pet.Name;
            if (!isNew) SpeciesComboBox.SelectedValue = pet.Species;
            BreedTextBox.Text = pet.Breed;
            SexComboBox.SelectedValue = pet.Sex;
            BirthDatePicker.SelectedDate = pet.BirthDate;
            WeightTextBox.Text = pet.Weight > 0 ? pet.Weight.ToString("0.###") : "";
            OwnerComboBox.SelectedItem = pet.Client ?? defaultOwner;
            NotesTextBox.Text = pet.Notes;

            Loaded += (s, e) => NameTextBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (name.Length == 0)
            {
                ValidationMessage.Show(this, "Error_PetNameRequired", NameTextBox);
                return;
            }

            if (!(SpeciesComboBox.SelectedValue is Species species))
            {
                ValidationMessage.Show(this, "Error_SpeciesRequired", SpeciesComboBox);
                return;
            }

            if (BirthDatePicker.SelectedDate > DateTime.Today)
            {
                ValidationMessage.Show(this, "Error_BirthDateInFuture", BirthDatePicker);
                return;
            }

            double weight = 0;
            bool hasWeight = WeightTextBox.Text.Trim().Length > 0;
            if (hasWeight && (!NumberParser.TryParseDouble(WeightTextBox.Text, out weight) ||
                              weight < 0 || weight > MaxWeightKg))
            {
                ValidationMessage.Show(this, "Error_WeightInvalid", WeightTextBox);
                return;
            }

            if (!(OwnerComboBox.SelectedItem is Client owner))
            {
                ValidationMessage.Show(this, "Error_OwnerRequired", OwnerComboBox);
                return;
            }

            _pet.Name = name;
            _pet.Species = species;
            _pet.Breed = BreedTextBox.Text.Trim();
            _pet.Sex = SexComboBox.SelectedValue is Sex sex ? sex : Sex.Unknown;
            _pet.BirthDate = BirthDatePicker.SelectedDate;
            _pet.Weight = weight;
            _pet.Notes = NotesTextBox.Text.Trim();
            _pet.SetOwner(owner);
            DialogResult = true;
        }
    }
}
