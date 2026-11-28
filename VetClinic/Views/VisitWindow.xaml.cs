using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Views
{
    public partial class VisitWindow : Window
    {
        private readonly Visit _visit;

        public VisitWindow(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors)
        {
            InitializeComponent();
            _visit = visit;
            Title = visit.Id == 0 ? "Новий прийом" : "Редагування прийому";

            PetBox.ItemsSource = pets.OrderBy(p => p.Name).ToList();
            DoctorBox.ItemsSource = doctors.ToList();

            PetBox.SelectedItem = visit.Pet;
            DateBox.SelectedDate = visit.Date.Date;
            TimeBox.Text = visit.Date.ToString("HH:mm");
            DoctorBox.Text = visit.Doctor;
            ComplaintBox.Text = visit.Complaint;
            DiagnosisBox.Text = visit.Diagnosis;
            TreatmentBox.Text = visit.Treatment;
            CostBox.Text = visit.Cost > 0 ? visit.Cost.ToString("0.##") : "";
            PaidBox.IsChecked = visit.IsPaid;

            Loaded += (s, e) =>
            {
                if (PetBox.SelectedItem == null) PetBox.Focus();
                else DoctorBox.Focus();
            };
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetBox.SelectedItem is Pet pet)) { Error("Оберіть тварину.", PetBox); return; }

            if (DateBox.SelectedDate == null) { Error("Вкажіть дату прийому.", DateBox); return; }

            if (!TimeSpan.TryParseExact(TimeBox.Text.Trim(), new[] { @"h\:mm", @"hh\:mm" },
                    CultureInfo.InvariantCulture, out TimeSpan time) || time.TotalHours >= 24)
            {
                Error("Вкажіть час у форматі ГГ:ХХ, наприклад 09:30.", TimeBox);
                return;
            }

            string doctor = DoctorBox.Text.Trim();
            if (doctor.Length == 0) { Error("Вкажіть лікаря.", DoctorBox); return; }

            decimal cost = 0;
            if (CostBox.Text.Trim().Length > 0 &&
                (!Parse.TryDecimal(CostBox.Text, out cost) || cost < 0))
            {
                Error("Вартість має бути невід'ємним числом.", CostBox);
                return;
            }

            _visit.Pet = pet;
            _visit.PetId = pet.Id;
            _visit.Date = DateBox.SelectedDate.Value.Date + time;
            _visit.Doctor = doctor;
            _visit.Complaint = ComplaintBox.Text.Trim();
            _visit.Diagnosis = DiagnosisBox.Text.Trim();
            _visit.Treatment = TreatmentBox.Text.Trim();
            _visit.Cost = cost;
            _visit.IsPaid = PaidBox.IsChecked == true;
            DialogResult = true;
        }

        private void Error(string text, UIElement focus)
        {
            MessageBox.Show(this, text, "Перевірка даних", MessageBoxButton.OK, MessageBoxImage.Warning);
            focus.Focus();
        }
    }
}
