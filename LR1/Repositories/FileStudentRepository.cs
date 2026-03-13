using System.Text.Json;
using LR1.Abstractions;
using LR1.Entities;

namespace LR1.Repositories;

public class FileStudentRepository : IStudentRepository
{
    private readonly string _textFilePath;
    private readonly string _structFilePath;

    public FileStudentRepository(string textFilePath, string structFilePath)
    {
        _textFilePath = textFilePath;
        _structFilePath = structFilePath;
    }

    public void SaveAsText(Student student)
    {
        var studentData = $"{student.Id},{student.FirstName},{student.LastName}," +
                          $"{student.DateOfBirth:yyyy-MM-dd},{student.Gender},{student.PhoneNumber}," +
                          $"{student.Email},{student.University},{student.Faculty},{student.CourseNumber}";
                              
        File.AppendAllText(_textFilePath, studentData + Environment.NewLine);
    }

    public void SaveAsStruct(Student student)
    {
        var json = JsonSerializer.Serialize(student);
        File.AppendAllText(_structFilePath, json + Environment.NewLine);
    }
}