using System.Collections.Generic;
using VetClinic.Models;

namespace VetClinic.Services
{
    /// <summary>
    /// Інтерфейс для показу вікон і повідомлень.
    /// Завдяки йому ViewModel не залежить від конкретних вікон WPF.
    /// </summary>
    public interface IDialogService
    {
        bool EditClient(Client client);
        bool EditPet(Pet pet, IEnumerable<Client> clients);
        bool EditVisit(Visit visit, IEnumerable<Pet> pets, IEnumerable<string> doctors);

        void Info(string message);
        void Warning(string message);
        void Error(string message);
        bool Confirm(string message);
    }
}
