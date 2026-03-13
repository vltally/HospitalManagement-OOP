using LR1.Entities;
using LR1.Repositories;
using LR1.Services;

RunLevel1();
PrintSeparator();

RunLevel2();
PrintSeparator();

RunLevel3();

void RunLevel1()
{
    var student = new Student
    {
        Id = Guid.NewGuid(),
        FirstName = "Alexander",
        LastName = "Ivanenko",
        DateOfBirth = new DateTime(2004, 5, 15),
        Gender = "Male",
        PhoneNumber = "+380501234567",
        Email = "ivanenko@example.com",
        University = "KNU",
        Faculty = "Computer Science",
        CourseNumber = 2
    };

    var studentRepo = new FileStudentRepository("student_text.txt", "student_struct.txt");
    studentRepo.SaveAsText(student);
    studentRepo.SaveAsStruct(student);
    
    Console.WriteLine("Level 1: Student data saved successfully.");
}

void RunLevel2()
{
    var friends = new List<Friend>
    {
        new Friend("Sydorov", new DateTime(1980, 3, 7)),
        new Friend("Kovalenko", new DateTime(1995, 10, 15)),
        new Friend("Tkachenko", new DateTime(1998, 11, 22)),
        new Friend("Petrenko", new DateTime(2000, 1, 1))
    };

    var friendRepo = new FileFriendRepository("friends.txt");
    friendRepo.SaveAll(friends);

    var friendService = new FriendService(friendRepo);
    var autumnFriends = friendService.GetAutumnBornFriends();

    Console.WriteLine("Level 2: Friends born in autumn:");
    foreach (var friend in autumnFriends)
    {
        Console.WriteLine($"- {friend.LastName} ({friend.DateOfBirth:dd.MM.yyyy})");
    }
}

void RunLevel3()
{
    var skiers = new List<Skier>
    {
        new Skier("Shevchenko", new TimeSpan(10, 0, 0), new TimeSpan(10, 45, 30)),
        new Skier("Boyko", new TimeSpan(10, 1, 0), new TimeSpan(10, 40, 00)),
        new Skier("Melnyk", new TimeSpan(10, 2, 0), new TimeSpan(10, 50, 15)),
        new Skier("Hryhorenko", new TimeSpan(10, 3, 0), new TimeSpan(10, 42, 10))
    };

    var skierRepo = new FileSkierRepository("ski_protocol.txt");
    skierRepo.SaveAll(skiers);

    var skiService = new SkiRaceService(skierRepo);
    var thirdPlaceSkier = skiService.GetSkierByPlacement(3);

    Console.WriteLine("Level 3: Skier in 3rd place:");
    if (thirdPlaceSkier != null)
    {
        Console.WriteLine($"- {thirdPlaceSkier.LastName} with time: {thirdPlaceSkier.RaceDuration}");
    }
}

void PrintSeparator()
{
    Console.WriteLine(new string('-', 50));
}