using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LR4_5.Entities
{
    public class MedicalCard
    {
        [Key]
        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        
        public string BloodType { get; set; } = "Unknown";
        public string Allergies { get; set; } = "None";

        public virtual Patient? Patient { get; set; }
    }
}
