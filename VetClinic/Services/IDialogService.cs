using System.Collections.Generic;
using VetClinic.Models;

namespace VetClinic.Services
{
    /// <summary>
    /// Shows dialog windows and messages.
    /// Thanks to this interface the ViewModel does not depend on concrete WPF windows.
    /// </summary>
    public interface IDialogService
    {
        bool EditClient(Client client);
        bool EditPet(Pet pet, IEnumerable<Client> clients, Client defaultOwner);
        bool EditVisit(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors, Pet defaultPet);

        void ShowInfo(string message);
        void ShowWarning(string message);
        void ShowError(string message);
        bool Confirm(string message);
    }
}
