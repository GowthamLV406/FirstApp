using MyFirstApp.Models.Entities;
using MyFirstApp.Repositories;
using MyFirstApp.Utilities;

namespace LearningCSharp
{
    class LearningCSharp
    {
        public static void Main(string[] args)
        {
            var repo = new StudentRepository();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Student Manager ===");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All");
                Console.WriteLine("3. Search by ID");
                Console.WriteLine("4. Delete by ID");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine()!);
                        Console.Write("Name: ");
                        string name = Console.ReadLine()!;
                        Console.Write("School: ");
                        string school = Console.ReadLine()!;
                        repo.Add(new Student(id, name, school, new Dictionary<string, int>()));
                        Console.WriteLine("Student added!");
                        break;

                    case "2":
                        PrintHelper.PrintList(repo.GetAll());
                        break;

                    case "3":
                        Console.Write("Enter ID: ");
                        int searchId = int.Parse(Console.ReadLine()!);
                        var student = repo.GetById(searchId);
                        if (student != null)
                            Console.WriteLine(
                                $"Found: {student.StudentName} - {student.StudentSchool}"
                            );
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case "4":
                        Console.Write("Enter ID to delete: ");
                        int deleteId = int.Parse(Console.ReadLine()!);
                        if (repo.DeleteById(deleteId))
                            Console.WriteLine("Deleted!");
                        else
                            Console.WriteLine("Student not found.");
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Bye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
