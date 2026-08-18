using StudentRecords.App.Models;

namespace StudentRecords.App.Repositories;

    public class InMemoryStudentRepository : IStudentRepository
    {
        private List<Student> _students = new();

        public List<Student> GetAll()
        {
            return _students.ToList();
        }

        public void SaveAll(List<Student> students)
        {
            _students = students.ToList();
        }

    }

