using LR1.Entities;

namespace LR1.Abstractions;

public interface ISkierRepository
{
    void SaveAll(IEnumerable<Skier> skiers);
    IEnumerable<Skier> GetAll();
}