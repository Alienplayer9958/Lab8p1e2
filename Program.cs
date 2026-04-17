
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab8p1e2
{
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
        public double Tuition { get; set; }
    }

    public class StudentClubs
    {
        public int StudentID { get; set; }
        public string ClubName { get; set; }
    }

    public class StudentGPA
    {
        public int StudentID { get; set; }
        public double GPA { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IList<Student> studentList = new List<Student>()
            {
                new Student() { StudentID = 1, StudentName = "Frank Furter", Age = 55, Major="Hospitality", Tuition=3500.00} ,
                new Student() { StudentID = 2, StudentName = "Gina Host", Age = 21, Major="Hospitality", Tuition=4500.00 } ,
                new Student() { StudentID = 3, StudentName = "Cookie Crumb",  Age = 21, Major="CIT", Tuition=2500.00 } ,
                new Student() { StudentID = 4, StudentName = "Ima Script",  Age = 48, Major="CIT", Tuition=5500.00 } ,
                new Student() { StudentID = 5, StudentName = "Cora Coder",  Age = 35, Major="CIT", Tuition=1500.00 } ,
                new Student() { StudentID = 6, StudentName = "Ura Goodchild" , Age = 40, Major="Marketing", Tuition=500.00} ,
                new Student() { StudentID = 7, StudentName = "Take Mewith" , Age = 29, Major="Aerospace Engineering", Tuition=5500.00 }
            };

            IList<StudentGPA> studentGPAList = new List<StudentGPA>()
            {
                new StudentGPA() { StudentID = 1,  GPA=4.0} ,
                new StudentGPA() { StudentID = 2,  GPA=3.5} ,
                new StudentGPA() { StudentID = 3,  GPA=2.0 } ,
                new StudentGPA() { StudentID = 4,  GPA=1.5 } ,
                new StudentGPA() { StudentID = 5,  GPA=4.0 } ,
                new StudentGPA() { StudentID = 6,  GPA=2.5} ,
                new StudentGPA() { StudentID = 7,  GPA=1.0 }
            };

            IList<StudentClubs> studentClubList = new List<StudentClubs>()
            {
                new StudentClubs() {StudentID=1, ClubName="Photography" },
                new StudentClubs() {StudentID=1, ClubName="Game" },
                new StudentClubs() {StudentID=2, ClubName="Game" },
                new StudentClubs() {StudentID=5, ClubName="Photography" },
                new StudentClubs() {StudentID=6, ClubName="Game" },
                new StudentClubs() {StudentID=7, ClubName="Photography" },
                new StudentClubs() {StudentID=3, ClubName="PTK" },
            };

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("A) Group by GPA");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var groupGPA = studentGPAList
                .GroupBy(g => g.GPA);

            foreach (var group in groupGPA)
            {
                Console.WriteLine($"GPA: {group.Key}");
                foreach (var s in group)
                    Console.WriteLine($"  Student ID: {s.StudentID}");
            }

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nB) Sort + Group by Club");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var clubGroups = studentClubList
                .OrderBy(c => c.ClubName)
                .GroupBy(c => c.ClubName);

            foreach (var group in clubGroups)
            {
                Console.WriteLine($"Club: {group.Key}");
                foreach (var s in group)
                    Console.WriteLine($"  Student ID: {s.StudentID}");
            }

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nC) Count GPA between 2.5 and 4.0");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var gpaCount = studentGPAList
                .Where(g => g.GPA >= 2.5 && g.GPA <= 4.0)
                .Count();

            Console.WriteLine("Count: " + gpaCount);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nD) Average Tuition");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var avgTuition = studentList
                .Average(s => s.Tuition);

            Console.WriteLine("Average Tuition: " + avgTuition);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nE) Highest Tuition Student");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            double maxTuition = studentList.Max(s => s.Tuition);

            foreach (var s in studentList)
            {
                if (s.Tuition == maxTuition)
                {
                    Console.WriteLine($"{s.StudentName} | {s.Major} | {s.Tuition}");
                }
            }

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nF) Join Student + GPA");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var joinGPA = studentList
                .Join(studentGPAList,
                      s => s.StudentID,
                      g => g.StudentID,
                      (s, g) => new
                      {
                          s.StudentName,
                          s.Major,
                          g.GPA
                      });

            foreach (var item in joinGPA)
            {
                Console.WriteLine($"{item.StudentName} | {item.Major} | GPA: {item.GPA}");
            }

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nG) Students in Game Club");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            var gameClubStudents = studentList
                .Join(studentClubList,
                      s => s.StudentID,
                      c => c.StudentID,
                      (s, c) => new { s.StudentName, c.ClubName })
                .Where(x => x.ClubName == "Game")
                .Select(x => x.StudentName)
                .Distinct();

            foreach (var name in gameClubStudents)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
            Console.WriteLine("\nDone.");
            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-\n");
        }
    }
}