using LR1.Entities;

namespace LR1.Abstractions;

public interface IStudentRepository
{
    void SaveAsText(Student student);
    void SaveAsStruct(Student student);
}