using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LR6_7.Entities
{
    public class Treatment
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "General";

        public virtual ICollection<Patient> Recipients { get; set; } = new List<Patient>();

        public Treatment() { }
        public Treatment(string name, string type) { Name = name; Type = type; }
    }
}
