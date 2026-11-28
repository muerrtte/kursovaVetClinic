using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VetClinic.Models
{
    /// <summary>Pet owner (a client of the clinic).</summary>
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Email { get; set; } = "";

        /// <summary>
        /// Pets owned by this client. Not stored in the file:
        /// it is rebuilt from <see cref="Pet.ClientId"/> after loading.
        /// </summary>
        [JsonIgnore]
        public List<Pet> Pets { get; } = new List<Pet>();

        public override string ToString() => FullName;
    }
}
