using LR1.Entities;

namespace LR1.Abstractions;

public interface IFriendRepository
{
    void SaveAll(IEnumerable<Friend> friends);
    IEnumerable<Friend> GetAll();
}