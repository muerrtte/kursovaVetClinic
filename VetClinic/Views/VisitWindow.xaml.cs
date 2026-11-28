using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using VetClinic.Data;
using VetClinic.Localization;
using VetClinic.Models;

namespace VetClinic.Views
{
    /// <summary>Dialog for booking and editing a visit.</summary>
    public partial class VisitWindow : Window
    {
        private static readonly string[] TimeFormats = { @"h\:mm", @"hh\:mm" };

        private readonly Visit _visit;

        public VisitWindow(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors, Pet defaultPet = null)
        {
            InitializeComponent();
            _visit = visit;
            Title = Loc.Get(visit.Id == 0 ? "Title_VisitNew" : "Title_VisitEdit");

            PetComboBox.ItemsSource = pets.OrderBy(p => p.Name).ToList();
            DoctorComboBox.ItemsSource = doctors.ToList();

            PetComboBox.SelectedItem = visit.Pet ?? defaultPet;
            VisitDatePicker.SelectedDate = visit.Date.Date;
            TimeTextBox.Text = visit.Date.ToString("HH:mm");
            DoctorComboBox.Text = visit.Doctor;
            ComplaintTextBox.Text = visit.Complaint;
            DiagnosisTextBox.Text = visit.Diagnosis;
            TreatmentTextBox.Text = visit.Treatment;
            CostTextBox.Text = visit.Cost > 0 ? visit.Cost.ToString("0.##") : "";
            PaidCheckBox.IsChecked = visit.IsPaid;

            Loaded += (s, e) =>
            {
                if (PetComboBox.SelectedItem == null) PetComboBox.Focus();
                else DoctorComboBox.Focus();
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetComboBox.SelectedItem is Pet pet))
            {
                ValidationMessage.Show(this, "Error_PetRequired", PetComboBox);
                return;
            }

            if (VisitDatePicker.SelectedDate == null)
            {
                ValidationMessage.Show(this, "Error_DateRequired", VisitDatePicker);
                return;
            }

            bool timeValid = TimeSpan.TryParseExact(TimeTextBox.Text.Trim(), TimeFormats,
                                                    CultureInfo.InvariantCulture, out TimeSpan time) &&
                             time.TotalHours < 24;
            if (!timeValid)
            {
                ValidationMessage.Show(this, "Error_TimeInvalid", TimeTextBox);
                return;
            }

            string doctor = DoctorComboBox.Text.Trim();
            if (doctor.Length == 0)
            {
                ValidationMessage.Show(this, "Error_DoctorRequired", DoctorComboBox);
                return;
            }

            decimal cost = 0;
            bool hasCost = CostTextBox.Text.Trim().Length > 0;
            if (hasCost && (!NumberParser.TryParseDecimal(CostTextBox.Text, out cost) || cost < 0))
            {
                ValidationMessage.Show(this, "Error_CostInvalid", CostTextBox);
                return;
            }

            _visit.Date = VisitDatePicker.SelectedDate.Value.Date + time;
            _visit.Doctor = doctor;
            _visit.Complaint = ComplaintTextBox.Text.Trim();
            _visit.Diagnosis = DiagnosisTextBox.Text.Trim();
            _visit.Treatment = TreatmentTextBox.Text.Trim();
            _visit.Cost = cost;
            _visit.IsPaid = PaidCheckBox.IsChecked == true;
            _visit.SetPet(pet);
            DialogResult = true;
        }
    }
}
