
using System.Xml.Linq;

namespace StudentRecords.App.Models;


public class Person : IValidatable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }


    public virtual void Validate()
    {
        if (Id <= 0)
            throw new ArgumentOutOfRangeException(nameof(Id), "ID must be positive.");
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name is required.", nameof(Name));
        if (Age < 16 || Age > 120)
            throw new ArgumentOutOfRangeException(nameof(Age), "Age must be between 16 and 120.");
    }


    }



