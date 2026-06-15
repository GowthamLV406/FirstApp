using MyFirstApp.Models.Entities;

namespace MyFirstApp.Repositories
{
    class StudentRepository
    {
        private List<Student> _students = new();

        public void Add(Student student)
        {
            _students.Add(student);
        }

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.StudentId == id);
        }

        public bool DeleteById(int id)
        {
            var student = _students.FirstOrDefault(st => st.StudentId == id);
            if (student == null)
                return false;
            _students.Remove(student);
            return true;
        }

        public void Print()
        {
            foreach (var s in _students)
            {
                Console.WriteLine(
                    $"{s.StudentId},{s.StudentName},{s.StudentSchool},{s.StudentMarks}"
                );
            }
        }
    }
}
