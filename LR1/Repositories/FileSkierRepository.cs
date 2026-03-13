using LR1.Abstractions;
using LR1.Entities;

namespace LR1.Repositories;

public class FileSkierRepository : ISkierRepository
{
    private readonly string _filePath;

    public FileSkierRepository(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveAll(IEnumerable<Skier> skiers)
    {
        var lines = skiers.Select(s => $"{s.LastName},{s.StartTime},{s.FinishTime}");
        File.WriteAllLines(_filePath, lines);
    }

    public IEnumerable<Skier> GetAll()
    {
        if (!File.Exists(_filePath))
        {
            return Enumerable.Empty<Skier>();
        }

        return File.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseSkier);
    }

    private Skier ParseSkier(string line)
    {
        var parts = line.Split(',');
        return new Skier(
            parts[0],
            TimeSpan.Parse(parts[1]),
            TimeSpan.Parse(parts[2])
        );
    }
}