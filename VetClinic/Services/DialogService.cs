using System.Collections.Generic;
using System.Windows;
using VetClinic.Localization;
using VetClinic.Models;
using VetClinic.Views;

namespace VetClinic.Services
{
    /// <summary>Implementation of <see cref="IDialogService"/> based on WPF windows and MessageBox.</summary>
    public class DialogService : IDialogService
    {
        private readonly Window _owner;

        public DialogService(Window owner)
        {
            _owner = owner;
        }

        public bool EditClient(Client client) =>
            new ClientWindow(client) { Owner = _owner }.ShowDialog() == true;

        public bool EditPet(Pet pet, IEnumerable<Client> clients, Client defaultOwner) =>
            new PetWindow(pet, clients, defaultOwner) { Owner = _owner }.ShowDialog() == true;

        public bool EditVisit(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors, Pet defaultPet) =>
            new VisitWindow(visit, pets, doctors, defaultPet) { Owner = _owner }.ShowDialog() == true;

        public void ShowInfo(string message) =>
            MessageBox.Show(_owner, message, Loc.Get("Title_Info"), MessageBoxButton.OK, MessageBoxImage.Information);

        public void ShowWarning(string message) =>
            MessageBox.Show(_owner, message, Loc.Get("Title_Warning"), MessageBoxButton.OK, MessageBoxImage.Warning);

        public void ShowError(string message) =>
            MessageBox.Show(_owner, message, Loc.Get("Title_Error"), MessageBoxButton.OK, MessageBoxImage.Error);

        public bool Confirm(string message) =>
            MessageBox.Show(_owner, message, Loc.Get("Title_Confirm"), MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;
    }
}
