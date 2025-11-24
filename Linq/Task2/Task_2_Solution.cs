using static Linq.Utils;

namespace Linq.Task2
{
    internal class Task_2_Solution
    {
        public static void run()
        {
            List<BookWithAuthorName> books = Utils.GetBookWithAuthorNames();

            #region OrderBy()

            var result1 = books.OrderBy(b => b.Title).ToList();
            var result2 = books.OrderByDescending(b => b.Copies).ToList();
            var result3 = books.OrderBy(b => b.Author).ThenByDescending(b => b.Copies).ToList();
            var result4 = books.OrderBy(b => b.Title.Length).ThenBy(b => b.Title).ThenByDescending(b => b.Copies).ToList();

            #endregion OrderBy()

            #region Any() , ALL()

            var result5 = books.All(b => b.Title.Length > 3);
            var result6 = books.All(b => char.IsUpper(b.Title.First()));
            var result7 = books.Any(b => b.Title.Contains("LINQ", StringComparison.OrdinalIgnoreCase));
            var result8 = books.All(b => b.Copies > 5) || books.Any(b => b.Copies == 5);

            #endregion Any() , ALL()

            #region Append () , Prepend()

            var newBook = new BookWithAuthorName { Title = "The Alchemist", Author = "Paulo Coelho", Copies = 1988 };
            var result9 = books.Append(newBook).ToList();
            var anotherNewBook = new BookWithAuthorName { Title = "The Little Prince", Author = "Antoine de Saint-Exupéry", Copies = 1943 };
            var result10 = books.Prepend(anotherNewBook).ToList();
            var test = books.Prepend(anotherNewBook).Append(newBook).ToList();
            var result11 = test.Contains(newBook) && books.Contains(anotherNewBook);

            #endregion Append () , Prepend()

            #region SUM () , Count() , Average()

            List<int> lst = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21 };
            var result12_1 = lst.Sum(b => b % 2 == 0 ? b : 0);
            var result12_2 = lst.Count(b => b > 15);
            var result12_3 = lst.Where(b => b % 2 == 1).Average();
            var result12_4 = lst.Max() - lst.Min();
            var result12_5 = lst.OrderByDescending(n => n).Distinct().Skip(1).FirstOrDefault();
            var result12_6 = lst.Aggregate((acc, n) => acc = acc + n);
            var result12_7 = lst.Aggregate(1, (acc, n) => acc = acc * n);
            var result12_8 = lst.Select(n => n * n).ToList();

            #endregion SUM () , Count() , Average()

            #region Select

            List<string> titles = books.Select(b => b.Title).ToList();
            var result13 = titles.Select(t => t.Length).ToList();
            List<string> words = new List<string> { "hello world", "LINQ is awesome", "hello world" };
            var result14_1 = words.SelectMany(t => t).ToList();
            var result14_2 = words.Distinct().ToList();

            var students = new[]
                {
                    new { Name = "Ali", Age = 20 },
                    new { Name = "Sara", Age = 22 },
                    new { Name = "Omar", Age = 20 },
                    new { Name = "Mona", Age = 23 },
                    new { Name = "Hassan", Age = 22 }
                };
            var result15 = students.DistinctBy(s => s.Age).Select(s => $"{s.Name} ({s.Age})").ToList();

            #endregion Select

            #region GroupBy

            var sales = new List<(string Product, int Quantity)>
                {
                    ("Laptop", 5),
                    ("Phone", 10),
                    ("Laptop", 3),
                    ("Tablet", 7),
                    ("Phone", 2)
                };

            var result16 = sales
                .GroupBy(s => s.Product)
                .Select(g => new
                {
                    Product = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .Select(x => $"{x.Product}: {x.TotalQuantity}")
                .ToList();

            #endregion GroupBy

            #region Lookup

            var result17 = lst.ToLookup(n => n % 2 == 0 ? "Even" : "Odd").ToList();

            #endregion Lookup

            Utils.PrintHeader("OrderBy()");
            Utils.PrintSequnces("result1 - OrderBy Title", result1);
            Utils.PrintSequnces("result2 - OrderByDescending Copies", result2);
            Utils.PrintSequnces("result3 - OrderBy Author then by Copies desc", result3);
            Utils.PrintSequnces("result4 - OrderBy Title.Length then Title then Copies desc", result4);

            Utils.PrintHeader("Any() / All()");
            Utils.PrintScalar("result5 - All titles length > 3", result5);
            Utils.PrintScalar("result6 - All titles start with uppercase", result6);
            Utils.PrintScalar("result7 - Any title contains 'LINQ' (case-insensitive)", result7);
            Utils.PrintScalar("result8 - All copies > 5 OR Any copies == 0", result8);

            Utils.PrintHeader("Append / Prepend");
            Utils.PrintSequnces("result9 - books.Append(newBook)", result9);
            Utils.PrintSequnces("result10 - books.Prepend(anotherNewBook)", result10);
            Utils.PrintSequnces("test - prepend then append", test);
            Utils.PrintScalar("result11 - books.Contains(newBook) && books.Contains(anotherNewBook)", result11);

            Utils.PrintHeader("Aggregates");
            Utils.PrintScalar("result12_1 - Sum of even numbers", result12_1);
            Utils.PrintScalar("result12_2 - Count > 15", result12_2);
            Utils.PrintScalar("result12_3 - Average of odd-or-zero projection", result12_3);
            Utils.PrintScalar("result12_4 - Max - Min", result12_4);
            Utils.PrintScalar("result12_5 - Second max (custom aggregate)", result12_5);
            Utils.PrintScalar("result12_6 - Sum via Aggregate", result12_6);
            Utils.PrintScalar("result12_7 - Product via Aggregate", result12_7);
            Utils.PrintEnumerable("result12_8 - Squares", result12_8);

            Utils.PrintHeader("Select & Distinct");
            Utils.PrintEnumerable("titles", titles);
            Utils.PrintEnumerable("result13 - title lengths", result13);
            Utils.PrintEnumerable("result14_1 - all chars from words (SelectMany)", result14_1);
            Utils.PrintEnumerable("result14_2 - distinct words", result14_2);
            Utils.PrintEnumerable("result15 - distinct by age (Utils.Printed)", result15);

            Utils.PrintHeader("GroupBy");
            Utils.PrintEnumerable("result16 - sales totals by product", result16);

            Utils.PrintHeader("Lookup");
            Utils.PrintEnumerable("result17 - lookup even/odd", result17);
        }
    }
}