using System.Collections.Generic;
using VetClinic.Models;

namespace VetClinic.Data
{
    /// <summary>Усі дані клініки, що зберігаються в одному JSON-файлі.</summary>
    public class ClinicData
    {
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Pet> Pets { get; set; } = new List<Pet>();
        public List<Visit> Visits { get; set; } = new List<Visit>();
    }
}
