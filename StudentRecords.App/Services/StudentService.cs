using StudentRecords.App.Exceptions;
using StudentRecords.App.Models;
using StudentRecords.App.Repositories;

namespace StudentRecords.App.Services;

public class StudentService
{
    private readonly IStudentRepository _repository;
    private readonly List<Student> _students;
    private readonly ILogger _logger;

    public StudentService(IStudentRepository repository, ILogger logger)
    {
        _repository = repository;
        _students = repository.GetAll();
        _logger = logger;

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
        
        var newStudent = new Student
        {
            Id = id,
            Name = name,
            Age = age,
            Course = course
        };
        
        newStudent.Validate();

        newStudent.Name = newStudent.Name.Trim();
        newStudent.Course = newStudent.Course.Trim();

        if (_students.Any(s => s.Id == id))
            throw new InvalidOperationException($"Student ID {id} already exists.");

        _students.Add(newStudent);
        Save();
    }

    public void UpdateStudent(int id, string name, int age, string course)
    {
        
        Student student = GetById(id);

        student.Name = name;
        student.Age = age;
        student.Course = course;

        student.Validate();

        student.Name = student.Name.Trim();
        student.Course = student.Course.Trim();

        Save();
    }

    public void DeleteStudent(int id)
    {
        Student student = GetById(id);
        _students.Remove(student);
        Save();
    }

    private void Save() => _repository.SaveAll(_students);

}