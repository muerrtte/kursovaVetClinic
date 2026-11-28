using System.Collections.Generic;
using System.Windows;
using VetClinic.Models;
using VetClinic.Views;

namespace VetClinic.Services
{
    /// <summary>Реалізація IDialogService на основі вікон WPF і MessageBox.</summary>
    public class DialogService : IDialogService
    {
        private readonly Window _owner;

        public DialogService(Window owner)
        {
            _owner = owner;
        }

        public bool EditClient(Client client) =>
            new ClientWindow(client) { Owner = _owner }.ShowDialog() == true;

        public bool EditPet(Pet pet, IEnumerable<Client> clients) =>
            new PetWindow(pet, clients) { Owner = _owner }.ShowDialog() == true;

        public bool EditVisit(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors) =>
            new VisitWindow(visit, pets, doctors) { Owner = _owner }.ShowDialog() == true;

        public void Info(string message) =>
            MessageBox.Show(_owner, message, "Підказка", MessageBoxButton.OK, MessageBoxImage.Information);

        public void Warning(string message) =>
            MessageBox.Show(_owner, message, "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);

        public void Error(string message) =>
            MessageBox.Show(_owner, message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);

        public bool Confirm(string message) =>
            MessageBox.Show(_owner, message, "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;
    }
}
