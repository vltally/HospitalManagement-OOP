namespace LR4_5.Abstractions
{
    public interface IHospitalEntity
    {
        int Id { get; set; } // Key for EF
        string Name { get; set; }
    }
}
