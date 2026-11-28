using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;
using VetClinic.Data;
using VetClinic.Models;
using VetClinic.Services;

namespace VetClinic.ViewModels
{
    /// <summary>
    /// ViewModel головного вікна: містить колекції даних, фільтри, вибрані елементи
    /// та команди для кнопок. Вікно MainWindow лише відображає ці дані через прив'язки.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        public const int ClientsTab = 0, PetsTab = 1, VisitsTab = 2, StatsTab = 3;

        private readonly IDialogService _dialogs;

        // ------------------------------------------------------------ колекції

        public ObservableCollection<Client> Clients { get; }
        public ObservableCollection<Pet> Pets { get; }
        public ObservableCollection<Visit> Visits { get; }

        /// <summary>Представлення колекцій з фільтрацією та сортуванням (до них прив'язані таблиці).</summary>
        public ICollectionView ClientsView { get; }
        public ICollectionView PetsView { get; }
        public ICollectionView VisitsView { get; }

        // ------------------------------------------------------------ стан інтерфейсу

        private Client _selectedClient;
        public Client SelectedClient { get => _selectedClient; set => SetField(ref _selectedClient, value); }

        private Pet _selectedPet;
        public Pet SelectedPet { get => _selectedPet; set => SetField(ref _selectedPet, value); }

        private Visit _selectedVisit;
        public Visit SelectedVisit { get => _selectedVisit; set => SetField(ref _selectedVisit, value); }

        private int _selectedTab;
        public int SelectedTab
        {
            get => _selectedTab;
            set
            {
                if (SetField(ref _selectedTab, value) && value == StatsTab)
                    StatsText = BuildStats();
            }
        }

        private string _clientSearch = "";
        public string ClientSearch
        {
            get => _clientSearch;
            set { if (SetField(ref _clientSearch, value)) ClientsView.Refresh(); }
        }

        private string _petSearch = "";
        public string PetSearch
        {
            get => _petSearch;
            set { if (SetField(ref _petSearch, value)) PetsView.Refresh(); }
        }

        private string _visitSearch = "";
        public string VisitSearch
        {
            get => _visitSearch;
            set { if (SetField(ref _visitSearch, value)) VisitsView.Refresh(); }
        }

        private bool _onlyToday;
        public bool OnlyToday
        {
            get => _onlyToday;
            set { if (SetField(ref _onlyToday, value)) VisitsView.Refresh(); }
        }

        private bool _onlyUnpaid;
        public bool OnlyUnpaid
        {
            get => _onlyUnpaid;
            set { if (SetField(ref _onlyUnpaid, value)) VisitsView.Refresh(); }
        }

        private string _statusText;
        public string StatusText { get => _statusText; private set => SetField(ref _statusText, value); }

        private string _statsText;
        public string StatsText { get => _statsText; private set => SetField(ref _statsText, value); }

        // ------------------------------------------------------------ команди

        public ICommand AddClientCommand { get; }
        public ICommand EditClientCommand { get; }
        public ICommand DeleteClientCommand { get; }

        public ICommand AddPetCommand { get; }
        public ICommand EditPetCommand { get; }
        public ICommand DeletePetCommand { get; }
        public ICommand BookVisitCommand { get; }
        public ICommand PetHistoryCommand { get; }

        public ICommand AddVisitCommand { get; }
        public ICommand EditVisitCommand { get; }
        public ICommand DeleteVisitCommand { get; }
        public ICommand MarkPaidCommand { get; }

        // ------------------------------------------------------------ конструктор

        public MainViewModel(IDialogService dialogs)
        {
            _dialogs = dialogs;

            ClinicData data = LoadData();
            Clients = new ObservableCollection<Client>(data.Clients);
            Pets = new ObservableCollection<Pet>(data.Pets);
            Visits = new ObservableCollection<Visit>(data.Visits);
            LinkReferences();

            ClientsView = CreateView(Clients, FilterClient, nameof(Client.FullName), ListSortDirection.Ascending);
            PetsView = CreateView(Pets, FilterPet, nameof(Pet.Name), ListSortDirection.Ascending);
            VisitsView = CreateView(Visits, FilterVisit, nameof(Visit.Date), ListSortDirection.Descending);

            AddClientCommand = new RelayCommand(AddClient);
            EditClientCommand = new RelayCommand(EditClient, () => SelectedClient != null);
            DeleteClientCommand = new RelayCommand(DeleteClient, () => SelectedClient != null);

            AddPetCommand = new RelayCommand(AddPet);
            EditPetCommand = new RelayCommand(EditPet, () => SelectedPet != null);
            DeletePetCommand = new RelayCommand(DeletePet, () => SelectedPet != null);
            BookVisitCommand = new RelayCommand(() => AddVisit(SelectedPet), () => SelectedPet != null);
            PetHistoryCommand = new RelayCommand(ShowPetHistory, () => SelectedPet != null);

            AddVisitCommand = new RelayCommand(() => AddVisit(null));
            EditVisitCommand = new RelayCommand(EditVisit, () => SelectedVisit != null);
            DeleteVisitCommand = new RelayCommand(DeleteVisit, () => SelectedVisit != null);
            MarkPaidCommand = new RelayCommand(MarkPaid, () => SelectedVisit != null && !SelectedVisit.IsPaid);

            UpdateStatus();
        }

        private static ICollectionView CreateView<T>(ObservableCollection<T> source, Predicate<object> filter,
                                                     string sortBy, ListSortDirection direction)
        {
            ICollectionView view = CollectionViewSource.GetDefaultView(source);
            view.Filter = filter;
            view.SortDescriptions.Add(new SortDescription(sortBy, direction));
            return view;
        }

        // ------------------------------------------------------------ робота з даними

        private ClinicData LoadData()
        {
            try
            {
                return DataStore.Load();
            }
            catch (Exception ex)
            {
                string backup = "";
                try { backup = DataStore.BackupBrokenFile(); } catch { /* копію зробити не вдалося */ }
                _dialogs.Warning(
                    "Не вдалося прочитати файл даних:\n" + ex.Message +
                    (backup != "" ? "\n\nКопію файлу збережено як:\n" + backup : "") +
                    "\n\nПрограма запуститься з порожньою базою.");
                return new ClinicData();
            }
        }

        /// <summary>Відновлює посилання між об'єктами за їхніми Id після завантаження з файлу.</summary>
        private void LinkReferences()
        {
            foreach (Pet p in Pets)
                p.Client = Clients.FirstOrDefault(c => c.Id == p.ClientId);
            foreach (Visit v in Visits)
                v.Pet = Pets.FirstOrDefault(p => p.Id == v.PetId);
        }

        public void SaveAll()
        {
            try
            {
                DataStore.Save(new ClinicData
                {
                    Clients = Clients.ToList(),
                    Pets = Pets.ToList(),
                    Visits = Visits.ToList()
                });
            }
            catch (Exception ex)
            {
                _dialogs.Error("Не вдалося зберегти дані:\n" + ex.Message);
            }
        }

        /// <summary>Викликається після будь-якої зміни: оновлює таблиці та зберігає файл.</summary>
        private void Changed()
        {
            ClientsView.Refresh();
            PetsView.Refresh();
            VisitsView.Refresh();
            UpdateStatus();
            SaveAll();
        }

        private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

        private void UpdateStatus()
        {
            int today = Visits.Count(v => v.Date.Date == DateTime.Today);
            StatusText = $"Власників: {Clients.Count}   |   Тварин: {Pets.Count}   |   Прийомів: {Visits.Count}" +
                         $"   |   Сьогодні: {today}   |   Файл даних: {DataStore.FilePath}";
        }

        // ------------------------------------------------------------ фільтри

        private static bool Has(string source, string query) =>
            !string.IsNullOrEmpty(source) &&
            source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;

        private bool FilterClient(object item)
        {
            string q = ClientSearch.Trim();
            if (q.Length == 0) return true;
            var c = (Client)item;
            return Has(c.FullName, q) || Has(c.Phone, q) || Has(c.Address, q) || Has(c.Email, q);
        }

        private bool FilterPet(object item)
        {
            string q = PetSearch.Trim();
            if (q.Length == 0) return true;
            var p = (Pet)item;
            return Has(p.Name, q) || Has(p.Species, q) || Has(p.Breed, q) ||
                   Has(p.Client?.FullName, q) || Has(p.Client?.Phone, q);
        }

        private bool FilterVisit(object item)
        {
            var v = (Visit)item;
            if (OnlyToday && v.Date.Date != DateTime.Today) return false;
            if (OnlyUnpaid && v.IsPaid) return false;

            string q = VisitSearch.Trim();
            if (q.Length == 0) return true;
            return Has(v.Pet?.Name, q) || Has(v.Pet?.Client?.FullName, q) || Has(v.Doctor, q) ||
                   Has(v.Complaint, q) || Has(v.Diagnosis, q);
        }

        // ------------------------------------------------------------ власники

        private void AddClient()
        {
            var c = new Client();
            if (!_dialogs.EditClient(c)) return;
            c.Id = NextId(Clients.Select(x => x.Id));
            Clients.Add(c);
            Changed();
            SelectedClient = c;
        }

        private void EditClient()
        {
            if (_dialogs.EditClient(SelectedClient)) Changed();
        }

        private void DeleteClient()
        {
            Client c = SelectedClient;
            List<Pet> pets = Pets.Where(p => p.ClientId == c.Id).ToList();
            string msg = $"Видалити власника «{c.FullName}»?";
            if (pets.Count > 0)
                msg += $"\n\nРазом з ним буде видалено тварин: {pets.Count} " +
                       $"({string.Join(", ", pets.Select(p => p.Name))}) та всі їхні прийоми.";
            if (!_dialogs.Confirm(msg)) return;

            foreach (Pet p in pets) RemovePet(p);
            Clients.Remove(c);
            Changed();
        }

        // ------------------------------------------------------------ тварини

        private void AddPet()
        {
            if (Clients.Count == 0) { _dialogs.Info("Спочатку додайте хоча б одного власника."); return; }

            var p = new Pet { Client = SelectedClient };
            if (!_dialogs.EditPet(p, Clients)) return;
            p.Id = NextId(Pets.Select(x => x.Id));
            Pets.Add(p);
            Changed();
            SelectedPet = p;
        }

        private void EditPet()
        {
            if (_dialogs.EditPet(SelectedPet, Clients)) Changed();
        }

        private void DeletePet()
        {
            Pet p = SelectedPet;
            int count = Visits.Count(v => v.PetId == p.Id);
            string msg = $"Видалити тварину «{p.Name}»?";
            if (count > 0) msg += $"\n\nТакож буде видалено історію прийомів ({count}).";
            if (!_dialogs.Confirm(msg)) return;

            RemovePet(p);
            Changed();
        }

        /// <summary>Видаляє тварину разом з усіма її прийомами (каскадне видалення).</summary>
        private void RemovePet(Pet p)
        {
            foreach (Visit v in Visits.Where(v => v.PetId == p.Id).ToList())
                Visits.Remove(v);
            Pets.Remove(p);
        }

        private void ShowPetHistory()
        {
            OnlyToday = false;
            OnlyUnpaid = false;
            VisitSearch = SelectedPet.Name;
            SelectedTab = VisitsTab;
        }

        // ------------------------------------------------------------ прийоми

        private void AddVisit(Pet pet)
        {
            if (Pets.Count == 0) { _dialogs.Info("Спочатку додайте хоча б одну тварину."); return; }

            var v = new Visit
            {
                Pet = pet,
                Date = DateTime.Today.AddHours(Math.Min(DateTime.Now.Hour + 1, 23))
            };
            if (!_dialogs.EditVisit(v, Pets, Doctors())) return;
            v.Id = NextId(Visits.Select(x => x.Id));
            Visits.Add(v);
            Changed();
            SelectedVisit = v;
        }

        private void EditVisit()
        {
            if (_dialogs.EditVisit(SelectedVisit, Pets, Doctors())) Changed();
        }

        private void DeleteVisit()
        {
            Visit v = SelectedVisit;
            if (!_dialogs.Confirm($"Видалити прийом від {v.Date:dd.MM.yyyy HH:mm} ({v.Pet?.Name})?")) return;
            Visits.Remove(v);
            Changed();
        }

        private void MarkPaid()
        {
            SelectedVisit.IsPaid = true;
            Changed();
        }

        /// <summary>Список лікарів, які вже є у прийомах (для підказки у полі «Лікар»).</summary>
        private List<string> Doctors() =>
            Visits.Select(v => v.Doctor)
                  .Where(d => !string.IsNullOrWhiteSpace(d))
                  .Distinct()
                  .OrderBy(d => d)
                  .ToList();

        // ------------------------------------------------------------ статистика

        private string BuildStats()
        {
            var sb = new StringBuilder();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            sb.AppendLine("ЗАГАЛЬНІ ПОКАЗНИКИ");
            sb.AppendLine($"  Власників:                 {Clients.Count}");
            sb.AppendLine($"  Тварин:                    {Pets.Count}");
            sb.AppendLine($"  Прийомів усього:           {Visits.Count}");
            sb.AppendLine($"  Прийомів цього місяця:     {Visits.Count(v => v.Date >= monthStart)}");
            sb.AppendLine($"  Прийомів сьогодні:         {Visits.Count(v => v.Date.Date == DateTime.Today)}");
            sb.AppendLine();

            sb.AppendLine("ФІНАНСИ, грн");
            sb.AppendLine($"  Оплачено всього:           {Visits.Where(v => v.IsPaid).Sum(v => v.Cost),12:N2}");
            sb.AppendLine($"  Оплачено цього місяця:     {Visits.Where(v => v.IsPaid && v.Date >= monthStart).Sum(v => v.Cost),12:N2}");
            sb.AppendLine($"  Очікує оплати:             {Visits.Where(v => !v.IsPaid).Sum(v => v.Cost),12:N2}");
            sb.AppendLine();

            sb.AppendLine("ТВАРИНИ ЗА ВИДАМИ");
            foreach (var g in Pets.GroupBy(p => string.IsNullOrWhiteSpace(p.Species) ? "(не вказано)" : p.Species)
                                  .OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {g.Key,-26} {g.Count()}");
            sb.AppendLine();

            sb.AppendLine("ПРИЙОМИ ЗА ЛІКАРЯМИ");
            foreach (var g in Visits.GroupBy(v => string.IsNullOrWhiteSpace(v.Doctor) ? "(не вказано)" : v.Doctor)
                                    .OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {g.Key,-26} {g.Count(),4}   на суму {g.Sum(v => v.Cost),10:N2}");
            sb.AppendLine();

            sb.AppendLine("НАЙЧАСТІШІ ДІАГНОЗИ");
            var diagnoses = Visits.Where(v => !string.IsNullOrWhiteSpace(v.Diagnosis))
                                  .GroupBy(v => v.Diagnosis.Trim())
                                  .OrderByDescending(g => g.Count())
                                  .Take(5)
                                  .ToList();
            if (diagnoses.Count == 0) sb.AppendLine("  немає даних");
            foreach (var g in diagnoses)
                sb.AppendLine($"  {g.Key,-26} {g.Count()}");

            return sb.ToString();
        }
    }
}
