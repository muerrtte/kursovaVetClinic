using System;
using System.Text.Json.Serialization;

namespace VetClinic.Models
{
    /// <summary>Прийом (візит) тварини до лікаря.</summary>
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

        /// <summary>Посилання на тварину (відновлюється за PetId).</summary>
        [JsonIgnore]
        public Pet Pet { get; set; }
    }
}
