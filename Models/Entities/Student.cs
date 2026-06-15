namespace MyFirstApp.Models.Entities
{
    class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSchool { get; set; }
        public Dictionary<string, int> StudentMarks { get; set; }

        public Student(
            int studentId,
            string studentName,
            string studentSchool,
            Dictionary<string, int> studentMarks
        )
        {
            StudentId = studentId;
            StudentName = studentName;
            StudentSchool = studentSchool;
            StudentMarks = studentMarks;
        }

        public void WelcomeStudent(string s)
        {
            Console.WriteLine($"Hi, {s} {StudentName}");
        }
    }
}
