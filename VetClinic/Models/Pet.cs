using System;
using System.Text.Json.Serialization;

namespace VetClinic.Models
{
    /// <summary>Тварина — пацієнт клініки.</summary>
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Species { get; set; } = "";
        public string Breed { get; set; } = "";
        public string Sex { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public double Weight { get; set; }
        public int ClientId { get; set; }
        public string Notes { get; set; } = "";

        /// <summary>Посилання на власника (не зберігається у файл, відновлюється за ClientId).</summary>
        [JsonIgnore]
        public Client Client { get; set; }

        /// <summary>Вік тварини у вигляді тексту, наприклад «2 р. 3 міс.».</summary>
        [JsonIgnore]
        public string AgeText
        {
            get
            {
                if (BirthDate == null) return "—";
                DateTime b = BirthDate.Value.Date, t = DateTime.Today;
                int months = (t.Year - b.Year) * 12 + t.Month - b.Month;
                if (t.Day < b.Day) months--;
                if (months < 0) return "—";
                int years = months / 12;
                months %= 12;
                if (years == 0) return $"{months} міс.";
                return months == 0 ? $"{years} р." : $"{years} р. {months} міс.";
            }
        }

        public override string ToString() => $"{Name} ({Species}) — {Client?.FullName}";
    }
}
