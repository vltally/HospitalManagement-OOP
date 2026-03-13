namespace LR3.Abstractions
{
    /// <summary>
    /// Requirement 1: Interface with properties and indexer.
    /// </summary>
    public interface IHospitalEntity
    {
        string Id { get; }
        string Name { get; set; }
        
        // Interface indexer
        string this[string key] { get; }
    }

    /// <summary>
    /// Requirement 1: Interface inheritance.
    /// </summary>
    public interface IPatientActions : IHospitalEntity
    {
        void RequestCheckup();
    }
}
