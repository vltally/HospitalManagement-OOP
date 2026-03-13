namespace LR1.Entities;

public struct Student
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string University { get; set; }
    public string Faculty { get; set; }
    public int CourseNumber { get; set; }
}