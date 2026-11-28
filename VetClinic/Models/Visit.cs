using System;
using System.Text.Json.Serialization;

namespace VetClinic.Models
{
    /// <summary>A visit of a pet to the doctor.</summary>
    public class Visit
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public DateTime Date { get; set; }
        public string Doctor { get; set; } = "";
        public string Complaint { get; set; } = "";
        public string Diagnosis { get; set; } = "";
        public string Treatment { get; set; } = "";
        public decimal Cost { get; set; }
        public bool IsPaid { get; set; }

        /// <summary>The visiting pet. Not stored in the file: it is restored from <see cref="PetId"/>.</summary>
        [JsonIgnore]
        public Pet Pet { get; private set; }

        /// <summary>Sets the pet and keeps both sides of the relationship in sync.</summary>
        public void SetPet(Pet pet)
        {
            if (Pet == pet) return;
            Pet?.Visits.Remove(this);
            Pet = pet;
            if (pet == null) return;
            PetId = pet.Id;
            pet.Visits.Add(this);
        }
    }
}
