namespace LR1.Entities;

public class Friend
{
    public string LastName { get; }
    public DateTime DateOfBirth { get; }

    public Friend(string lastName, DateTime dateOfBirth)
    {
        LastName = lastName;
        DateOfBirth = dateOfBirth;
    }
}