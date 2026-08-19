using StudentRecords.App.Exceptions;
using StudentRecords.App.Repositories;
using StudentRecords.App.Services;
using ILogger = StudentRecords.App.Services.ILogger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

Console.WriteLine("Current directory: " + Directory.GetCurrentDirectory());

string dataPath = Path.Combine(
    Directory.GetCurrentDirectory(), "..", "StudentRecords.App", "bin", "Debug", "net10.0", "Data", "students.json");
dataPath = Path.GetFullPath(dataPath);

string logPath = Path.Combine(
    Directory.GetCurrentDirectory(), "..", "StudentRecords.App", "bin", "Debug", "net10.0", "Data", "activity.log");
logPath = Path.GetFullPath(logPath);

Console.WriteLine("Resolved students.json path: " + dataPath);

builder.Services.AddSingleton<IStudentRepository>(
    new JsonStudentRepository(dataPath));
builder.Services.AddSingleton<StudentRecords.App.Services.ILogger>(
    new FileLogger(logPath));
builder.Services.AddSingleton<StudentService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/students", (StudentService service) => service.GetAll());

app.MapGet("/api/students/{id}", (int id, StudentService service) => service.GetById(id));

app.MapGet("/api/students/search", (string name, StudentService service) => service.GetByName(name));

app.MapGet("/api/students/sorted", (string by, StudentService service) => service.GetSorted(by));

app.MapGet("/api/students/export/csv", (StudentService service) =>
{
    var rows = new List<string> { "Id,Name,Age,Course" };
    foreach (var student in service.GetAll())
    {
        rows.Add($"{student.Id},{student.Name},{student.Age},{student.Course}");
    }
    string csv = string.Join("\n", rows);
    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(csv);
    return Results.File(bytes, "text/csv", "students.csv");
});

//app.MapPost("/api/students", (StudentRequest request, StudentService service) =>
//{
//    service.AddStudent(request.Id, request.Name, request.Age, request.Course);
//    return Results.Ok("Student added.");
//});

//app.MapPut("/api/students/{id}", (int id, StudentRequest request, StudentService service) =>
//{
//    service.UpdateStudent(id, request.Name, request.Age, request.Course);
//    return Results.Ok("Student updated.");
//});


app.MapPost("/api/students", (StudentRequest request, StudentService service) =>
{
    try
    {
        service.AddStudent(request.Id, request.Name, request.Age, request.Course);
        return Results.Ok("Student added.");
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(ex.Message);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapPut("/api/students/{id}", (int id, StudentRequest request, StudentService service) =>
{
    try
    {
        service.UpdateStudent(id, request.Name, request.Age, request.Course);
        return Results.Ok("Student updated.");
    }
    catch (StudentNotFoundException ex)
    {
        return Results.NotFound(ex.Message);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapDelete("/api/students/{id}", (int id, StudentService service) =>
{
    service.DeleteStudent(id);
    return Results.Ok("Student deleted.");
});

app.Run();

public class StudentRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
}