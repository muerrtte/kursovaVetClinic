using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VetClinic.Models
{
    /// <summary>An animal registered as a patient of the clinic.</summary>
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public Species Species { get; set; }
        public string Breed { get; set; } = "";
        public Sex Sex { get; set; }
        public DateTime? BirthDate { get; set; }
        public double Weight { get; set; }
        public int ClientId { get; set; }
        public string Notes { get; set; } = "";

        /// <summary>Owner of the pet. Not stored in the file: it is restored from <see cref="ClientId"/>.</summary>
        [JsonIgnore]
        public Client Client { get; private set; }

        /// <summary>Visits of this pet. Not stored in the file: rebuilt from <see cref="Visit.PetId"/>.</summary>
        [JsonIgnore]
        public List<Visit> Visits { get; } = new List<Visit>();

        /// <summary>Age in full months, or null if the birth date is unknown.</summary>
        [JsonIgnore]
        public int? AgeInMonths
        {
            get
            {
                if (BirthDate == null) return null;
                DateTime birth = BirthDate.Value.Date, today = DateTime.Today;
                int months = (today.Year - birth.Year) * 12 + today.Month - birth.Month;
                if (today.Day < birth.Day) months--;
                return months < 0 ? (int?)null : months;
            }
        }

        /// <summary>
        /// Sets the owner and keeps both sides of the relationship in sync:
        /// the pet is removed from the old owner's list and added to the new one.
        /// </summary>
        public void SetOwner(Client owner)
        {
            if (Client == owner) return;
            Client?.Pets.Remove(this);
            Client = owner;
            if (owner == null) return;
            ClientId = owner.Id;
            owner.Pets.Add(this);
        }

        public override string ToString() => $"{Name} — {Client?.FullName}";
    }
}
