namespace LR1.Entities;

public class Skier
{
    public string LastName { get; }
    public TimeSpan StartTime { get; }
    public TimeSpan FinishTime { get; }
    public TimeSpan RaceDuration => FinishTime - StartTime;

    public Skier(string lastName, TimeSpan startTime, TimeSpan finishTime)
    {
        LastName = lastName;
        StartTime = startTime;
        FinishTime = finishTime;
    }
}