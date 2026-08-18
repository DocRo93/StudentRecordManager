namespace StudentRecords.App.Models;

public class Student : Person
{
    public string Course { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Id,-5} {Name,-20} {Age,-5} {Course}";
    }
}