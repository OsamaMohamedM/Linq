using Linq;
using static Linq.Utils;

namespace Task1
{
    public static class Task_1_Solution
    {
        public static void run()
        {
            var students = Utils.getStudents();

            #region Q3

            var result = from student in students where student.age > 15 select student;
            var result2 = from student in students where student.age < 20 && student.grade > 15 select student;

            #endregion Q3

            #region Q4

            var result3 = students.FirstOrDefault(s => s.age < 23 && s.grade > 80, new Student(0, "", 0, 0));
            var result4 = students.FirstOrDefault(s => s.name.Contains("z"));
            var result5 = students.Last(s => s.age > 20 && s.age < 25 && s.grade % 2 == 0);
            var result6 = students.LastOrDefault(s => s.grade < 60 || s.name.EndsWith('a'), new Student(0, "Unknown", 0, 0));
            var result7 = students.Find(s => s.id == 3);
            var result8 = students.FirstOrDefault(s => s.name == "Sara", new Student(0, "Unknown", 0, 0));

            #endregion Q4

            #region Q5

            List<int> lst = new List<int>()
            {
                1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20
            };
            var result9 = from num in lst where num % 2 == 0 && num > 15 select num;
            var result10 = lst.FindAll(num => num % 2 == 0 && num > 15);

            lst.Add(40);

            #endregion Q5

            #region Print Results

            PrintHeader("Q3 Results:");
            PrintSequnces("Students with age > 15:", result);
            PrintSequnces("Students with age < 20 and grade > 15:", result2);

            PrintHeader("Q4 Results:");
            PrintScalar("First student with age < 23 and grade > 80", result3);
            PrintScalar("First student with 'z' in name", result4 != null ? result4 : "No student found");
            PrintScalar("Last student with age between 20 and 25 (exclusive) and even grade", result5);
            PrintScalar("Last student with grade < 60 or name ends with 'a'", result6);
            PrintScalar("Student with ID 3", result7 != null ? result7 : "No student found");
            PrintScalar("Student named Sara", result8);

            PrintHeader("Q5 Results:");
            PrintEnumerable("Even numbers greater than 15 (query syntax):", result9);
            PrintEnumerable("Even numbers greater than 15 (method syntax):", result10);

            #endregion Print Results
        }
    }
}