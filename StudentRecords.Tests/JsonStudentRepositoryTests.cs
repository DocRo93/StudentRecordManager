using NUnit.Framework;
using StudentRecords.App.Models;
using StudentRecords.App.Repositories;

namespace StudentRecords.Tests;

[TestFixture]
public class JsonStudentRepositoryTests
{
    private string _testFilePath = null!;
    private JsonStudentRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _testFilePath = Path.Combine(Path.GetTempPath(), $"test_students_{Guid.NewGuid()}.json");
        _repository = new JsonStudentRepository(_testFilePath);
    }

    //Deletes the test json file
    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_testFilePath))
            File.Delete(_testFilePath);
    }

    [Test]
    public void GetAll_FileDoesNotExist_ReturnsEmptyList()
    {
        List<Student> result = _repository.GetAll();
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void SaveAll_ThenGetAll_RoundTripsCorrectly()
    {
        var students = new List<Student>
        {
            new Student { Id = 1, Name = "Maya", Age = 22, Course = "Testing" }
        };

        _repository.SaveAll(students);
        List<Student> result = _repository.GetAll();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Maya"));
    }
}