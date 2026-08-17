using StudentRecords.App.Exceptions;
using StudentRecords.App.Models;
using StudentRecords.App.Repositories;
using StudentRecords.App.Services;

IStudentRepository repository =
    new JsonStudentRepository(Path.Combine("Data", "students.json"));
StudentService service = new StudentService(repository);

while (true)
{
    Console.Clear();
    Console.WriteLine("====================================");
    Console.WriteLine(" STUDENT RECORDS MANAGER");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Add student");
    Console.WriteLine("2. List students");
    Console.WriteLine("3. Find student by ID");
    Console.WriteLine("4. Find student by name");
    Console.WriteLine("5. Update student");
    Console.WriteLine("6. Delete student");
    Console.WriteLine("7. Exit");
    Console.Write("Choice: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1": AddStudent(service); break;
            case "2": ListStudents(service); break;
            case "3": FindStudent(service); break;
            case "4": FindStudentName(service); break;
            case "5": UpdateStudent(service); break;
            case "6": DeleteStudent(service); break;
            case "7": return;
            default: Console.WriteLine("Invalid menu option."); break;
        }
    }
    catch (StudentNotFoundException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation error: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (IOException ex)
    {
        Console.WriteLine($"File error: {ex.Message}");
    }

    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;
        Console.WriteLine("Please enter a valid whole number.");
    }
}

static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string value = (Console.ReadLine() ?? string.Empty).Trim();
        if (value.Length > 0) return value;
        Console.WriteLine("A value is required.");
    }
}

static void AddStudent(StudentService service)
{
    int id = ReadInt("ID: ");
    string name = ReadRequired("Name: ");
    int age = ReadInt("Age: ");
    string course = ReadRequired("Course: ");
    service.AddStudent(id, name, age, course);
    Console.WriteLine("Student added.");
}

static void ListStudents(StudentService service)
{
    Console.WriteLine("ID    Name                 Age   Course");
    Console.WriteLine(new string('-', 55));
    foreach (var student in service.GetAll())
        Console.WriteLine(student);
}

static void FindStudent(StudentService service)
{
    int id = ReadInt("Student ID: ");
    Console.WriteLine(service.GetById(id));
}

static void FindStudentName(StudentService service)
{
    string name = ReadRequired("Student name: ");
    List<Student> matches = service.GetByName(name);

    if (matches.Count == 0)
    {
        Console.WriteLine("No students found matching that name.");
    }
    else
    {
        foreach (var student in matches)
            Console.WriteLine(student);

    }
}

static void UpdateStudent(StudentService service)
{
    int id = ReadInt("Student ID: ");
    string name = ReadRequired("New name: ");
    int age = ReadInt("New age: ");
    string course = ReadRequired("New course: ");
    service.UpdateStudent(id, name, age, course);
    Console.WriteLine("Student updated.");
}

static void DeleteStudent(StudentService service)
{
    int id = ReadInt("Student ID: ");
    service.DeleteStudent(id);
    Console.WriteLine("Student deleted.");
}