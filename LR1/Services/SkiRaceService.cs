using LR1.Abstractions;
using LR1.Entities;

namespace LR1.Services;

public class SkiRaceService
{
    private readonly ISkierRepository _skierRepository;

    public SkiRaceService(ISkierRepository skierRepository)
    {
        _skierRepository = skierRepository;
    }

    public Skier? GetSkierByPlacement(int placementNumber)
    {
        if (placementNumber < 1)
        {
            return null;
        }

        return _skierRepository.GetAll()
            .OrderBy(skier => skier.RaceDuration)
            .Skip(placementNumber - 1)
            .FirstOrDefault();
    }
}