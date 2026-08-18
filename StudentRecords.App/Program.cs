using StudentRecords.App.Exceptions;
using StudentRecords.App.Models;
using StudentRecords.App.Repositories;
using StudentRecords.App.Services;
using System.Text.Json;
using System.Xml.Linq;

IStudentRepository repository =
    new JsonStudentRepository(Path.Combine("Data", "students.json"));
ILogger logger =
    new FileLogger(Path.Combine("Data", "activity.log"));
StudentService service = new StudentService(repository, logger);



while (true)
{
    Console.Clear();
    Console.WriteLine("====================================");
    Console.WriteLine(" STUDENT RECORDS MANAGER");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Add student");
    Console.WriteLine("2. Find student by ID");
    Console.WriteLine("3. Find student by name");
    Console.WriteLine("4. Update student");
    Console.WriteLine("5. Delete student");
    Console.WriteLine("6. Exit");
    Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
    Console.WriteLine("List and sort students: ");
    Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<");
    Console.WriteLine("7. by datetime added");
    Console.WriteLine("8. by name");
    Console.WriteLine("9. by age");
    Console.WriteLine("10. by course");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("Statistics: ");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("11. Course summary");
    Console.WriteLine("12. Export all data to csv file");
    Console.WriteLine(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
    Console.WriteLine("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<");
    Console.Write("Choice: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1": AddStudent(service); break;
            case "2": FindStudent(service); break;
            case "3": FindStudentName(service); break;
            case "4": UpdateStudent(service); break;
            case "5": DeleteStudent(service); break;
            case "6": return;
            case "7": ListStudents(service); break;
            case "8": SortListStudents(service, "name"); break;
            case "9": SortListStudents(service, "age"); break;
            case "10": SortListStudents(service, "course"); break;
            case "11": CourseSummary(service); break;
            case "12": ExportCSV(service); break;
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

void AddStudent(StudentService service)
{
    int id = ReadInt("ID: ");
    string name = ReadRequired("Name: ");
    int age = ReadInt("Age: ");
    string course = ReadRequired("Course: ");
    service.AddStudent(id, name, age, course);
    Console.WriteLine("Student added.");
    logger.Log($"Added student: {id}, {name}, {age}, {course}");
}

//Lists all students in the order they were added
static void ListStudents(StudentService service)
{
    Console.WriteLine("ID    Name                 Age   Course");
    Console.WriteLine(new string('-', 55));
    foreach (var student in service.GetAll())
        Console.WriteLine(student);
}

//Sorts students by name, age and course
static void SortListStudents(StudentService service, string sortBy)
{
    Console.WriteLine($"Student list sorted by {sortBy}");
    Console.WriteLine("ID    Name                 Age   Course");
    Console.WriteLine(new string('-', 55));
    List<Student> studentObj = service.GetSorted(sortBy);
    studentObj.ForEach(student =>  Console.WriteLine(student));
}

//Shows stats about each course
static void CourseSummary(StudentService service)
{
    Console.WriteLine();
    Console.WriteLine("Course:                No. of students:");
    Console.WriteLine(new string('-', 55));
    Dictionary<string, int> courseSum = service.GetCourseSummary();
    foreach (KeyValuePair<string, int> course in courseSum)
    {
        Console.WriteLine($" {course.Key, -25}   {course.Value, 5}");
    }
}

//Exports all data to a csv file
void ExportCSV(StudentService service)
{
    List<string> rows = new() { "Id,Name,Age,Course" };

    foreach (var student in service.GetAll())
    {
        rows.Add($"{student.Id},{student.Name},{student.Age},{student.Course}");
    }

    File.WriteAllLines(Path.Combine("Data", "students.csv"), rows);
    Console.WriteLine("All student data successfully exported to CSV file.");
    logger.Log("Exported CSV file");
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

void UpdateStudent(StudentService service)
{
    int id = ReadInt("Student ID: ");
    string name = ReadRequired("New name: ");
    int age = ReadInt("New age: ");
    string course = ReadRequired("New course: ");
    service.UpdateStudent(id, name, age, course);
    Console.WriteLine("Student updated.");
    logger.Log($"Updated student: {id}, {name}, {age}, {course}");
}

void DeleteStudent(StudentService service)
{
    int id = ReadInt("Student ID: ");
    service.DeleteStudent(id);
    Console.WriteLine("Student deleted.");
    logger.Log($"Deleted student: ID: {id}");
}