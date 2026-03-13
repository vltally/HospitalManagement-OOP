using System;
using System.ComponentModel.DataAnnotations;

namespace LR6_7.Abstractions
{
    public abstract class HospitalMember : IHospitalEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public HospitalMember() { }
        public HospitalMember(string name) { Name = name; }

        public virtual string GetStatus() => $"[{Id}] {Name}";
    }
}
