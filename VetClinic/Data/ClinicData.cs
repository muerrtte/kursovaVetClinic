using System.Collections.Generic;
using System.Linq;
using VetClinic.Models;

namespace VetClinic.Data
{
    /// <summary>All clinic data that is stored in a single JSON file.</summary>
    public class ClinicData
    {
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Pet> Pets { get; set; } = new List<Pet>();
        public List<Visit> Visits { get; set; } = new List<Visit>();

        /// <summary>
        /// Restores the object references after loading. The file keeps only the ids
        /// (Pet.ClientId, Visit.PetId); here both directions are rebuilt:
        /// Pet.Client / Client.Pets and Visit.Pet / Pet.Visits.
        /// </summary>
        public void LinkReferences()
        {
            Dictionary<int, Client> clients = Clients.ToDictionary(c => c.Id);
            Dictionary<int, Pet> pets = Pets.ToDictionary(p => p.Id);

            foreach (Pet pet in Pets)
                pet.SetOwner(clients.TryGetValue(pet.ClientId, out Client owner) ? owner : null);

            foreach (Visit visit in Visits)
                visit.SetPet(pets.TryGetValue(visit.PetId, out Pet pet) ? pet : null);
        }
    }
}
