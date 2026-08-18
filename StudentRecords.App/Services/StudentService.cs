using StudentRecords.App.Exceptions;
using StudentRecords.App.Models;
using StudentRecords.App.Repositories;

namespace StudentRecords.App.Services;

public class StudentService
{
    private readonly IStudentRepository _repository;
    private readonly List<Student> _students;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
        _students = repository.GetAll();
    }

    public IReadOnlyList<Student> GetAll() => _students.AsReadOnly();

    public Student GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id)
             ?? throw new StudentNotFoundException(id);
    }

    public List<Student> GetByName(string name)
    {
        return _students.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
    }


    //Sorts the list _students in order of name, age and course:
    public List<Student> GetSorted(string sortBy)
    {
        return sortBy switch
        {
            "name" => _students.OrderBy(s => s.Name).ToList(),
            "age" => _students.OrderBy(s => s.Age).ToList(),
            "course" => _students.OrderBy(s => s.Course).ToList(),
            _ => _students.ToList()
        };

    }

    //Gets course stats
    public Dictionary<string, int> GetCourseSummary()
    {
        Dictionary<string, int> summary = _students
            .GroupBy(s => s.Course)
            .ToDictionary(g => g.Key, g => g.Count());
        return summary;
    }

    public void AddStudent(int id, string name, int age, string course)
    {
        Validate(id, name, age, course);

        if (_students.Any(s => s.Id == id))
            throw new InvalidOperationException($"Student ID {id} already exists.");

        _students.Add(new Student
        {
            Id = id,
            Name = name.Trim(),
            Age = age,
            Course = course.Trim()
        });

        Save();
    }

    public void UpdateStudent(int id, string name, int age, string course)
    {
        Validate(id, name, age, course);
        Student student = GetById(id);

        student.Name = name.Trim();
        student.Age = age;
        student.Course = course.Trim();
        Save();
    }

    public void DeleteStudent(int id)
    {
        Student student = GetById(id);
        _students.Remove(student);
        Save();
    }

    private void Save() => _repository.SaveAll(_students);
    private static void Validate(int id, string name, int age, string course)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "ID must be positive.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (age < 16 || age > 120)
            throw new ArgumentOutOfRangeException(nameof(age), "Age must be between 16 and 120.");
        if (string.IsNullOrWhiteSpace(course))
            throw new ArgumentException("Course is required.", nameof(course));
    }
}