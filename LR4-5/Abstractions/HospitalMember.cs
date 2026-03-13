using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LR4_5.Abstractions
{
    public abstract class HospitalMember : IHospitalEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Static linked list excluded for DB logic (EF handles tracking)
        
        public HospitalMember() { }
        public HospitalMember(string name) { Name = name; }

        public virtual string GetStatus() => $"[{Id}] {Name}";
    }
}
