using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using VetClinic.Data;
using VetClinic.Models;
using VetClinic.Views;

namespace VetClinic
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Client> _clients;
        private readonly ObservableCollection<Pet> _pets;
        private readonly ObservableCollection<Visit> _visits;

        private readonly ICollectionView _clientsView;
        private readonly ICollectionView _petsView;
        private readonly ICollectionView _visitsView;

        public MainWindow()
        {
            InitializeComponent();

            ClinicData data = LoadData();
            _clients = new ObservableCollection<Client>(data.Clients);
            _pets = new ObservableCollection<Pet>(data.Pets);
            _visits = new ObservableCollection<Visit>(data.Visits);
            LinkReferences();

            _clientsView = CollectionViewSource.GetDefaultView(_clients);
            _clientsView.Filter = FilterClient;
            _clientsView.SortDescriptions.Add(new SortDescription(nameof(Client.FullName), ListSortDirection.Ascending));

            _petsView = CollectionViewSource.GetDefaultView(_pets);
            _petsView.Filter = FilterPet;
            _petsView.SortDescriptions.Add(new SortDescription(nameof(Pet.Name), ListSortDirection.Ascending));

            _visitsView = CollectionViewSource.GetDefaultView(_visits);
            _visitsView.Filter = FilterVisit;
            _visitsView.SortDescriptions.Add(new SortDescription(nameof(Visit.Date), ListSortDirection.Descending));

            ClientsGrid.ItemsSource = _clientsView;
            PetsGrid.ItemsSource = _petsView;
            VisitsGrid.ItemsSource = _visitsView;

            UpdateStatus();
        }

        // ---------------------------------------------------------------- дані

        private static ClinicData LoadData()
        {
            try
            {
                return DataStore.Load();
            }
            catch (Exception ex)
            {
                string backup = "";
                try { backup = DataStore.BackupBrokenFile(); } catch { /* ігноруємо */ }
                MessageBox.Show(
                    "Не вдалося прочитати файл даних:\n" + ex.Message +
                    (backup != "" ? "\n\nКопію файлу збережено як:\n" + backup : "") +
                    "\n\nПрограма запуститься з порожньою базою.",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return new ClinicData();
            }
        }

        /// <summary>Відновлює посилання між об'єктами за їхніми Id.</summary>
        private void LinkReferences()
        {
            foreach (Pet p in _pets)
                p.Client = _clients.FirstOrDefault(c => c.Id == p.ClientId);
            foreach (Visit v in _visits)
                v.Pet = _pets.FirstOrDefault(p => p.Id == v.PetId);
        }

        private void SaveAll()
        {
            try
            {
                DataStore.Save(new ClinicData
                {
                    Clients = _clients.ToList(),
                    Pets = _pets.ToList(),
                    Visits = _visits.ToList()
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти дані:\n" + ex.Message,
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshAll()
        {
            _clientsView.Refresh();
            _petsView.Refresh();
            _visitsView.Refresh();
            UpdateStatus();
        }

        private void Changed()
        {
            RefreshAll();
            SaveAll();
        }

        private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

        private void UpdateStatus()
        {
            int today = _visits.Count(v => v.Date.Date == DateTime.Today);
            StatusText.Text =
                $"Власників: {_clients.Count}   |   Тварин: {_pets.Count}   |   Прийомів: {_visits.Count}" +
                $"   |   Сьогодні: {today}   |   Файл даних: {DataStore.FilePath}";
        }

        private static void Hint(string text) =>
            MessageBox.Show(text, "Підказка", MessageBoxButton.OK, MessageBoxImage.Information);

        private static bool Confirm(string text) =>
            MessageBox.Show(text, "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;

        // ---------------------------------------------------------------- фільтри

        private static bool Has(string source, string query) =>
            !string.IsNullOrEmpty(source) &&
            source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;

        private bool FilterClient(object item)
        {
            string q = ClientSearch.Text.Trim();
            if (q.Length == 0) return true;
            var c = (Client)item;
            return Has(c.FullName, q) || Has(c.Phone, q) || Has(c.Address, q) || Has(c.Email, q);
        }

        private bool FilterPet(object item)
        {
            string q = PetSearch.Text.Trim();
            if (q.Length == 0) return true;
            var p = (Pet)item;
            return Has(p.Name, q) || Has(p.Species, q) || Has(p.Breed, q) ||
                   Has(p.Client?.FullName, q) || Has(p.Client?.Phone, q);
        }

        private bool FilterVisit(object item)
        {
            var v = (Visit)item;
            if (OnlyToday.IsChecked == true && v.Date.Date != DateTime.Today) return false;
            if (OnlyUnpaid.IsChecked == true && v.IsPaid) return false;

            string q = VisitSearch.Text.Trim();
            if (q.Length == 0) return true;
            return Has(v.Pet?.Name, q) || Has(v.Pet?.Client?.FullName, q) || Has(v.Doctor, q) ||
                   Has(v.Complaint, q) || Has(v.Diagnosis, q);
        }

        private void ClientSearch_TextChanged(object sender, TextChangedEventArgs e) => _clientsView?.Refresh();
        private void PetSearch_TextChanged(object sender, TextChangedEventArgs e) => _petsView?.Refresh();
        private void VisitSearch_TextChanged(object sender, TextChangedEventArgs e) => _visitsView?.Refresh();
        private void VisitFilter_Changed(object sender, RoutedEventArgs e) => _visitsView?.Refresh();

        // ---------------------------------------------------------------- власники

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var c = new Client();
            if (new ClientWindow(c) { Owner = this }.ShowDialog() != true) return;
            c.Id = NextId(_clients.Select(x => x.Id));
            _clients.Add(c);
            ClientsGrid.SelectedItem = c;
            Changed();
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (!(ClientsGrid.SelectedItem is Client c)) { Hint("Оберіть власника у списку."); return; }
            if (new ClientWindow(c) { Owner = this }.ShowDialog() == true)
                Changed();
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (!(ClientsGrid.SelectedItem is Client c)) { Hint("Оберіть власника у списку."); return; }

            List<Pet> pets = _pets.Where(p => p.ClientId == c.Id).ToList();
            string msg = $"Видалити власника «{c.FullName}»?";
            if (pets.Count > 0)
                msg += $"\n\nРазом з ним буде видалено тварин: {pets.Count} " +
                       $"({string.Join(", ", pets.Select(p => p.Name))}) та всі їхні прийоми.";
            if (!Confirm(msg)) return;

            foreach (Pet p in pets) RemovePet(p);
            _clients.Remove(c);
            Changed();
        }

        // ---------------------------------------------------------------- тварини

        private void AddPet_Click(object sender, RoutedEventArgs e)
        {
            if (_clients.Count == 0) { Hint("Спочатку додайте хоча б одного власника."); return; }

            var p = new Pet { Client = ClientsGrid.SelectedItem as Client };
            if (new PetWindow(p, _clients) { Owner = this }.ShowDialog() != true) return;
            p.Id = NextId(_pets.Select(x => x.Id));
            _pets.Add(p);
            PetsGrid.SelectedItem = p;
            Changed();
        }

        private void EditPet_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetsGrid.SelectedItem is Pet p)) { Hint("Оберіть тварину у списку."); return; }
            if (new PetWindow(p, _clients) { Owner = this }.ShowDialog() == true)
                Changed();
        }

        private void DeletePet_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetsGrid.SelectedItem is Pet p)) { Hint("Оберіть тварину у списку."); return; }
            int count = _visits.Count(v => v.PetId == p.Id);
            string msg = $"Видалити тварину «{p.Name}»?";
            if (count > 0) msg += $"\n\nТакож буде видалено історію прийомів ({count}).";
            if (!Confirm(msg)) return;

            RemovePet(p);
            Changed();
        }

        private void RemovePet(Pet p)
        {
            foreach (Visit v in _visits.Where(v => v.PetId == p.Id).ToList())
                _visits.Remove(v);
            _pets.Remove(p);
        }

        private void BookVisit_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetsGrid.SelectedItem is Pet p)) { Hint("Оберіть тварину у списку."); return; }
            AddVisit(p);
        }

        private void PetHistory_Click(object sender, RoutedEventArgs e)
        {
            if (!(PetsGrid.SelectedItem is Pet p)) { Hint("Оберіть тварину у списку."); return; }
            OnlyToday.IsChecked = false;
            OnlyUnpaid.IsChecked = false;
            VisitSearch.Text = p.Name;
            Tabs.SelectedItem = VisitsTab;
        }

        // ---------------------------------------------------------------- прийоми

        private void AddVisit_Click(object sender, RoutedEventArgs e) => AddVisit(null);

        private void AddVisit(Pet pet)
        {
            if (_pets.Count == 0) { Hint("Спочатку додайте хоча б одну тварину."); return; }

            var v = new Visit
            {
                Pet = pet,
                Date = DateTime.Today.AddHours(Math.Min(DateTime.Now.Hour + 1, 23))
            };
            if (new VisitWindow(v, _pets, Doctors()) { Owner = this }.ShowDialog() != true) return;
            v.Id = NextId(_visits.Select(x => x.Id));
            _visits.Add(v);
            Changed();
            VisitsGrid.SelectedItem = v;
        }

        private void EditVisit_Click(object sender, RoutedEventArgs e)
        {
            if (!(VisitsGrid.SelectedItem is Visit v)) { Hint("Оберіть прийом у списку."); return; }
            if (new VisitWindow(v, _pets, Doctors()) { Owner = this }.ShowDialog() == true)
                Changed();
        }

        private void DeleteVisit_Click(object sender, RoutedEventArgs e)
        {
            if (!(VisitsGrid.SelectedItem is Visit v)) { Hint("Оберіть прийом у списку."); return; }
            if (!Confirm($"Видалити прийом від {v.Date:dd.MM.yyyy HH:mm} ({v.Pet?.Name})?")) return;
            _visits.Remove(v);
            Changed();
        }

        private void MarkPaid_Click(object sender, RoutedEventArgs e)
        {
            if (!(VisitsGrid.SelectedItem is Visit v)) { Hint("Оберіть прийом у списку."); return; }
            if (v.IsPaid) { Hint("Цей прийом уже оплачено."); return; }
            v.IsPaid = true;
            Changed();
        }

        private List<string> Doctors() =>
            _visits.Select(v => v.Doctor)
                   .Where(d => !string.IsNullOrWhiteSpace(d))
                   .Distinct()
                   .OrderBy(d => d)
                   .ToList();

        // ---------------------------------------------------------------- статистика

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // подія «спливає» і від DataGrid, тому перевіряємо джерело
            if (e.Source != Tabs || _visits == null) return;
            if (Tabs.SelectedItem == StatsTab) StatsText.Text = BuildStats();
        }

        private string BuildStats()
        {
            var sb = new StringBuilder();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            sb.AppendLine("ЗАГАЛЬНІ ПОКАЗНИКИ");
            sb.AppendLine($"  Власників:                 {_clients.Count}");
            sb.AppendLine($"  Тварин:                    {_pets.Count}");
            sb.AppendLine($"  Прийомів усього:           {_visits.Count}");
            sb.AppendLine($"  Прийомів цього місяця:     {_visits.Count(v => v.Date >= monthStart)}");
            sb.AppendLine($"  Прийомів сьогодні:         {_visits.Count(v => v.Date.Date == DateTime.Today)}");
            sb.AppendLine();

            sb.AppendLine("ФІНАНСИ, грн");
            sb.AppendLine($"  Оплачено всього:           {_visits.Where(v => v.IsPaid).Sum(v => v.Cost),12:N2}");
            sb.AppendLine($"  Оплачено цього місяця:     {_visits.Where(v => v.IsPaid && v.Date >= monthStart).Sum(v => v.Cost),12:N2}");
            sb.AppendLine($"  Очікує оплати:             {_visits.Where(v => !v.IsPaid).Sum(v => v.Cost),12:N2}");
            sb.AppendLine();

            sb.AppendLine("ТВАРИНИ ЗА ВИДАМИ");
            foreach (var g in _pets.GroupBy(p => string.IsNullOrWhiteSpace(p.Species) ? "(не вказано)" : p.Species)
                                   .OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {g.Key,-26} {g.Count()}");
            sb.AppendLine();

            sb.AppendLine("ПРИЙОМИ ЗА ЛІКАРЯМИ");
            foreach (var g in _visits.GroupBy(v => string.IsNullOrWhiteSpace(v.Doctor) ? "(не вказано)" : v.Doctor)
                                     .OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {g.Key,-26} {g.Count(),4}   на суму {g.Sum(v => v.Cost),10:N2}");
            sb.AppendLine();

            sb.AppendLine("НАЙЧАСТІШІ ДІАГНОЗИ");
            var diagnoses = _visits.Where(v => !string.IsNullOrWhiteSpace(v.Diagnosis))
                                   .GroupBy(v => v.Diagnosis.Trim())
                                   .OrderByDescending(g => g.Count())
                                   .Take(5)
                                   .ToList();
            if (diagnoses.Count == 0) sb.AppendLine("  немає даних");
            foreach (var g in diagnoses)
                sb.AppendLine($"  {g.Key,-26} {g.Count()}");

            return sb.ToString();
        }

        // ---------------------------------------------------------------- закриття

        private void Window_Closing(object sender, CancelEventArgs e) => SaveAll();
    }
}
