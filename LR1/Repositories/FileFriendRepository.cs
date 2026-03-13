using LR1.Abstractions;
using LR1.Entities;

namespace LR1.Repositories;

public class FileFriendRepository : IFriendRepository
{
    private readonly string _filePath;

    public FileFriendRepository(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveAll(IEnumerable<Friend> friends)
    {
        var lines = friends.Select(f => $"{f.LastName}-{f.DateOfBirth:d.MM.yyyy}");
        File.WriteAllLines(_filePath, lines);
    }

    public IEnumerable<Friend> GetAll()
    {
        if (!File.Exists(_filePath))
        {
            return Enumerable.Empty<Friend>();
        }

        return File.ReadAllLines(_filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseFriend);
    }

    private Friend ParseFriend(string line)
    {
        var parts = line.Split('-');
        var lastName = parts[0].Trim();
        var dateOfBirth = DateTime.ParseExact(parts[1].Trim(), "d.MM.yyyy", null);
            
        return new Friend(lastName, dateOfBirth);
    }
}