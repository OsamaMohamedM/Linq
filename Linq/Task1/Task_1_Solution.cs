
using Microsoft.VisualBasic;

namespace Task1
{
    public static class Task_1_Solution
    {

        static public void run()
        {
            List<Student> students = new List<Student>()
        {
            new Student(1, "Alice", 20, 85.5m),
            new Student(2, "Bob", 22, 78.2m),
            new Student(3, "Charlie", 21, 91.0m),
            new Student(4, "David", 23, 65.1m),
            new Student(5, "zve", 20, 89.9m),
            new Student(6, "Frank", 24, 72.5m),
            new Student(7, "Grace", 21, 94.3m),
            new Student(8, "Heidi", 22, 81.7m),
            new Student(9, "Ivan", 20, 76.8m),
            new Student(10, "Judy", 23, 90.1m),
            new Student(11, "Kevin", 21, 68.0m),
            new Student(12, "Liam", 22, 88.4m),
            new Student(13, "Mia", 20, 92.6m),
            new Student(14, "Noah", 24, 70.3m),
            new Student(15, "Olivia", 21, 83.9m),
            new Student(16, "Peter", 23, 79.5m),
            new Student(17, "Quinn", 20, 95.0m),
            new Student(18, "Rachel", 22, 60.2m),
            new Student(19, "Sara", 21, 87.1m),
            new Student(20, "Tina", 23, 93.8m)
        };
            #region Q3
            var result = from student in students where student.age > 15 select student;
            var result2 = from student in students where student.age < 20 && student.grade > 15 select student;
            #endregion

            #region Q4
            var result3 = students.FirstOrDefault(s => s.age < 23 && s.grade > 80, new Student(0, "", 0, 0));
            var result4 = students.FirstOrDefault(s => s.name.Contains("z"));
            if (result4 == null)
            {
                Console.WriteLine("No student found with 'z' in their name.");
            }
            var result5 = students.Last(s => s.age > 20 && s.age < 25 && s.grade % 2 == 0);
            var result6 = students.LastOrDefault(s => s.grade < 60 || s.name.EndsWith('a'), new Student(0, "Unknown", 0, 0));
            var result7 = students.Find(s => s.id == 3);
            var result8 = students.FirstOrDefault(s => s.name == "Sara", new Student(0, "Unknown", 0, 0));
            #endregion


            #region Q5
            List<int> lst = new List<int>()
            {
                1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20
            };
            var result9 = from num in lst where num % 2 == 0 && num > 15 select num;
            var result10 = lst.FindAll(num => num % 2 == 0 && num > 15);

            lst.Add(40);
            #endregion

            #region Print Results
            Console.WriteLine("Q3 Results:");
            Console.WriteLine("Students with age > 15:");
            foreach (var student in result)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine("\nStudents with age < 20 and grade > 15:");
            foreach (var student in result2)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("\nQ4 Results:");
            Console.WriteLine($"First student with age < 23 and grade > 80: {result3}");
            Console.WriteLine($"First student with 'z' in name: {(result4 != null ? result4.ToString() : "No student found")}");
            Console.WriteLine($"Last student with age between 20 and 25 (exclusive) and even grade: {result5}");
            Console.WriteLine($"Last student with grade < 60 or name ends with 'a': {result6}");
            Console.WriteLine($"Student with ID 3: {result7}");
            Console.WriteLine($"Student named Sara: {result8}");

            Console.WriteLine("\nQ5 Results:");
            Console.WriteLine("Even numbers greater than 15 (query syntax):");
            foreach (var num in result9)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine("\nEven numbers greater than 15 (method syntax):");
            foreach (var num in result10)
            {
                Console.WriteLine(num);
            }
            #endregion

        }

    }
    internal class Student
    {
        public int id;
        public string name;
        public int age;
        public decimal grade;
        public Student(int id, string name, int age, decimal grade)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.grade = grade;
        }
        public override string ToString()
        {
            return $"ID: {id}, Name: {name}, Age: {age}, Grade: {grade}";
        }
    }
}