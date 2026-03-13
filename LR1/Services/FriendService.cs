using LR1.Abstractions;
using LR1.Entities;

namespace LR1.Services;

public class FriendService
{
    private readonly IFriendRepository _friendRepository;

    public FriendService(IFriendRepository friendRepository)
    {
        _friendRepository = friendRepository;
    }

    public IEnumerable<Friend> GetAutumnBornFriends()
    {
        return _friendRepository.GetAll()
            .Where(friend => friend.DateOfBirth.Month >= 9 && friend.DateOfBirth.Month <= 11);
    }
}