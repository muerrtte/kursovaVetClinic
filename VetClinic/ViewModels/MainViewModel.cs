using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;
using VetClinic.Data;
using VetClinic.Localization;
using VetClinic.Models;
using VetClinic.Services;

namespace VetClinic.ViewModels
{
    /// <summary>
    /// ViewModel of the main window: holds the data collections, filters, selected items
    /// and commands for the buttons. MainWindow only displays this data through bindings.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        public const int ClientsTab = 0, PetsTab = 1, VisitsTab = 2, StatsTab = 3;
        private const int TopDiagnosesCount = 5;
        private const int StatsLabelWidth = 27;

        private readonly IDialogService _dialogs;

        // ------------------------------------------------------------ collections

        public ObservableCollection<Client> Clients { get; }
        public ObservableCollection<Pet> Pets { get; }
        public ObservableCollection<Visit> Visits { get; }

        /// <summary>Views of the collections with filtering and sorting (the tables are bound to them).</summary>
        public ICollectionView ClientsView { get; }
        public ICollectionView PetsView { get; }
        public ICollectionView VisitsView { get; }

        // ------------------------------------------------------------ interface state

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
            set
            {
                if (!SetField(ref _visitSearch, value)) return;
                // typing another text in the search box leaves the "history of one pet" mode
                if (_historyPet != null && value != _historyPet.Name) _historyPet = null;
                VisitsView.Refresh();
            }
        }

        /// <summary>
        /// Pet whose visit history is shown. The filter compares the object itself, not the name,
        /// so pets with the same name do not get into each other's history.
        /// </summary>
        private Pet _historyPet;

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

        public IReadOnlyList<Language> Languages => LanguageManager.Supported;

        public Language SelectedLanguage
        {
            get => LanguageManager.Current;
            set => LanguageManager.Change(value);
        }

        // ------------------------------------------------------------ commands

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

        // ------------------------------------------------------------ constructor

        public MainViewModel(IDialogService dialogs)
        {
            _dialogs = dialogs;

            ClinicData data = LoadData();
            Clients = new ObservableCollection<Client>(data.Clients);
            Pets = new ObservableCollection<Pet>(data.Pets);
            Visits = new ObservableCollection<Visit>(data.Visits);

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

        // ------------------------------------------------------------ data

        private ClinicData LoadData()
        {
            try
            {
                return DataStore.Load();
            }
            catch (Exception ex)
            {
                string backupPath = "";
                try { backupPath = DataStore.BackupBrokenFile(); } catch { /* the copy could not be made */ }

                string message = Loc.Format("Message_LoadFailed", ex.Message);
                if (backupPath != "") message += Loc.Format("Message_BackupSaved", backupPath);
                _dialogs.ShowWarning(message + Loc.Get("Message_StartEmpty"));
                return new ClinicData();
            }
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
                _dialogs.ShowError(Loc.Format("Message_SaveFailed", ex.Message));
            }
        }

        /// <summary>Called after every change: refreshes the tables and saves the file.</summary>
        private void OnDataChanged()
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
            StatusText = Loc.Format("Status_Summary", Clients.Count, Pets.Count, Visits.Count, today, DataStore.FilePath);
        }

        // ------------------------------------------------------------ filters

        private static bool Contains(string source, string query) =>
            !string.IsNullOrEmpty(source) &&
            source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;

        private bool FilterClient(object item)
        {
            string query = ClientSearch.Trim();
            if (query.Length == 0) return true;
            var client = (Client)item;
            return Contains(client.FullName, query) || Contains(client.Phone, query) ||
                   Contains(client.Address, query) || Contains(client.Email, query);
        }

        private bool FilterPet(object item)
        {
            string query = PetSearch.Trim();
            if (query.Length == 0) return true;
            var pet = (Pet)item;
            return Contains(pet.Name, query) || Contains(Loc.EnumText(pet.Species), query) ||
                   Contains(pet.Breed, query) || Contains(pet.Client?.FullName, query) ||
                   Contains(pet.Client?.Phone, query);
        }

        private bool FilterVisit(object item)
        {
            var visit = (Visit)item;
            if (OnlyToday && visit.Date.Date != DateTime.Today) return false;
            if (OnlyUnpaid && visit.IsPaid) return false;

            if (_historyPet != null) return visit.Pet == _historyPet;

            string query = VisitSearch.Trim();
            if (query.Length == 0) return true;
            return Contains(visit.Pet?.Name, query) || Contains(visit.Pet?.Client?.FullName, query) ||
                   Contains(visit.Doctor, query) || Contains(visit.Complaint, query) ||
                   Contains(visit.Diagnosis, query);
        }

        // ------------------------------------------------------------ owners

        private void AddClient()
        {
            var client = new Client();
            if (!_dialogs.EditClient(client)) return;

            client.Id = NextId(Clients.Select(c => c.Id));
            Clients.Add(client);
            OnDataChanged();
            SelectedClient = client;
        }

        private void EditClient()
        {
            if (_dialogs.EditClient(SelectedClient)) OnDataChanged();
        }

        private void DeleteClient()
        {
            Client client = SelectedClient;
            List<Pet> pets = client.Pets.ToList();

            string message = Loc.Format("Confirm_DeleteClient", client.FullName);
            if (pets.Count > 0)
                message += Loc.Format("Confirm_DeleteClientPets", pets.Count, string.Join(", ", pets.Select(p => p.Name)));
            if (!_dialogs.Confirm(message)) return;

            foreach (Pet pet in pets) RemovePet(pet);
            Clients.Remove(client);
            OnDataChanged();
        }

        // ------------------------------------------------------------ pets

        private void AddPet()
        {
            if (Clients.Count == 0)
            {
                _dialogs.ShowInfo(Loc.Get("Message_AddClientFirst"));
                return;
            }

            var pet = new Pet();
            if (!_dialogs.EditPet(pet, Clients, SelectedClient)) return;

            pet.Id = NextId(Pets.Select(p => p.Id));
            Pets.Add(pet);
            OnDataChanged();
            SelectedPet = pet;
        }

        private void EditPet()
        {
            if (_dialogs.EditPet(SelectedPet, Clients, null)) OnDataChanged();
        }

        private void DeletePet()
        {
            Pet pet = SelectedPet;
            string message = Loc.Format("Confirm_DeletePet", pet.Name);
            if (pet.Visits.Count > 0) message += Loc.Format("Confirm_DeletePetVisits", pet.Visits.Count);
            if (!_dialogs.Confirm(message)) return;

            RemovePet(pet);
            OnDataChanged();
        }

        /// <summary>Removes a pet together with all its visits (cascade delete).</summary>
        private void RemovePet(Pet pet)
        {
            foreach (Visit visit in pet.Visits.ToList())
                RemoveVisit(visit);
            pet.SetOwner(null);
            Pets.Remove(pet);
            if (_historyPet == pet) _historyPet = null;
        }

        private void ShowPetHistory()
        {
            Pet pet = SelectedPet;
            OnlyToday = false;
            OnlyUnpaid = false;
            VisitSearch = pet.Name;
            _historyPet = pet;
            VisitsView.Refresh();
            SelectedTab = VisitsTab;
        }

        // ------------------------------------------------------------ visits

        private void AddVisit(Pet pet)
        {
            if (Pets.Count == 0)
            {
                _dialogs.ShowInfo(Loc.Get("Message_AddPetFirst"));
                return;
            }

            var visit = new Visit { Date = DateTime.Today.AddHours(Math.Min(DateTime.Now.Hour + 1, 23)) };
            if (!_dialogs.EditVisit(visit, Pets, GetDoctors(), pet)) return;

            visit.Id = NextId(Visits.Select(v => v.Id));
            Visits.Add(visit);
            OnDataChanged();
            SelectedVisit = visit;
        }

        private void EditVisit()
        {
            if (_dialogs.EditVisit(SelectedVisit, Pets, GetDoctors(), null)) OnDataChanged();
        }

        private void DeleteVisit()
        {
            Visit visit = SelectedVisit;
            if (!_dialogs.Confirm(Loc.Format("Confirm_DeleteVisit", visit.Date, visit.Pet?.Name))) return;

            RemoveVisit(visit);
            OnDataChanged();
        }

        private void RemoveVisit(Visit visit)
        {
            visit.SetPet(null);
            Visits.Remove(visit);
        }

        private void MarkPaid()
        {
            SelectedVisit.IsPaid = true;
            OnDataChanged();
        }

        /// <summary>Doctors that already appear in the visits (suggestions for the "Doctor" field).</summary>
        private List<string> GetDoctors() =>
            Visits.Select(v => v.Doctor)
                  .Where(d => !string.IsNullOrWhiteSpace(d))
                  .Distinct()
                  .OrderBy(d => d)
                  .ToList();

        // ------------------------------------------------------------ statistics

        private string BuildStats()
        {
            var sb = new StringBuilder();
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            string notSpecified = Loc.Get("Stats_NotSpecified");

            void Line(string labelKey, object value, string format = "") =>
                sb.AppendLine(string.Format("  {0," + -StatsLabelWidth + "}{1" + format + "}", Loc.Get(labelKey), value));

            sb.AppendLine(Loc.Get("Stats_General"));
            Line("Stats_Owners", Clients.Count);
            Line("Stats_Pets", Pets.Count);
            Line("Stats_VisitsTotal", Visits.Count);
            Line("Stats_VisitsMonth", Visits.Count(v => v.Date >= monthStart));
            Line("Stats_VisitsToday", Visits.Count(v => v.Date.Date == DateTime.Today));
            sb.AppendLine();

            sb.AppendLine(Loc.Get("Stats_Finance"));
            Line("Stats_PaidTotal", Visits.Where(v => v.IsPaid).Sum(v => v.Cost), ",12:N2");
            Line("Stats_PaidMonth", Visits.Where(v => v.IsPaid && v.Date >= monthStart).Sum(v => v.Cost), ",12:N2");
            Line("Stats_Unpaid", Visits.Where(v => !v.IsPaid).Sum(v => v.Cost), ",12:N2");
            sb.AppendLine();

            sb.AppendLine(Loc.Get("Stats_BySpecies"));
            foreach (var group in Pets.GroupBy(p => p.Species).OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {Loc.EnumText(group.Key),-StatsLabelWidth}{group.Count()}");
            sb.AppendLine();

            sb.AppendLine(Loc.Get("Stats_ByDoctor"));
            foreach (var group in Visits.GroupBy(v => string.IsNullOrWhiteSpace(v.Doctor) ? notSpecified : v.Doctor)
                                        .OrderByDescending(g => g.Count()))
                sb.AppendLine($"  {group.Key,-StatsLabelWidth}{group.Count(),4}   {Loc.Get("Stats_Amount")} {group.Sum(v => v.Cost),10:N2}");
            sb.AppendLine();

            sb.AppendLine(Loc.Get("Stats_TopDiagnoses"));
            var diagnoses = Visits.Where(v => !string.IsNullOrWhiteSpace(v.Diagnosis))
                                  .GroupBy(v => v.Diagnosis.Trim())
                                  .OrderByDescending(g => g.Count())
                                  .Take(TopDiagnosesCount)
                                  .ToList();
            if (diagnoses.Count == 0) sb.AppendLine("  " + Loc.Get("Stats_NoData"));
            foreach (var group in diagnoses)
                sb.AppendLine($"  {group.Key,-StatsLabelWidth}{group.Count()}");

            return sb.ToString();
        }
    }
}
