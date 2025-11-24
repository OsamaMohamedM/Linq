using static Linq.Utils;

namespace Linq.Task3
{
    internal class Task_3_Solution
    {
        public static void run()
        {
            var numbers = Enumerable.Range(1, 100);

            #region Chunk()

            var result1 = numbers.Chunk(2).Select(s => s.Sum());
            var result2 = numbers.Chunk(3).Select(s => s.Max());

            #endregion Chunk()

            #region Take()

            var result3 = numbers.TakeWhile(s => s < 30).TakeLast(2);
            var result4 = numbers.TakeWhile(s => s % 15 != 0).TakeLast(2);

            #endregion Take()

            #region Skip()

            var reuslt5 = numbers.Skip(2).SkipWhile(s => s < 50).SkipLast(1);
            var reuslt6 = numbers.SkipWhile(s => s % 9 != 0).TakeWhile(s => s < 20);

            #endregion Skip()

            #region Pagination

            List<string> names = new List<string>() {
            "Alice", "Bob", "Charlie", "David", "Eve","Frank", "Grace", "Heidi", "Ivan", "Judy","Osama","Ahmed"
            };
            int sz = names.Count;
            int pageSize = 3;
            var result7 = names.Skip((1) * pageSize).Take(pageSize);

            #endregion Pagination

            #region ElementAt() , ElementByDefault()

            var result8 = numbers.ElementAtOrDefault(200);

            #endregion ElementAt() , ElementByDefault()

            #region Concat()

            var first = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var second = new List<int> { 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            var result9 = first.Concat(second).Distinct();

            #endregion Concat()

            #region Union()

            List<int> third = Enumerable.Range(12, 20).ToList();
            var reuslt10 = first.Union(second).Union(third).OrderBy(s => s);

            #endregion Union()

            #region LINQ Queries

            var books = Utils.GetBooksWithAuthorId();
            var authors = Utils.GetAuthors();
            var result11 = books.Join(
                authors,
                b => b.AuthorID,
                a => a.Id,
                (b, a) => new
                {
                    Title = b.Title,
                    AuthorName = b.Title,
                }
                );

            var result12 = authors.GroupJoin(
                books,
                a => a.Id,
                b => b.AuthorID,
                (a, b) => new
                {
                    AuthorName = a.Name,
                    Books = string.Join(", ", b.Select(bk => bk.Title))
                }
                );

            var result13 = authors.LeftJoin(
                books,
                a => a.Id,
                b => b.AuthorID,
                (a, b) => new
                {
                    AuthorName = a.Name,
                    BookTitle = b?.Title ?? "No Book"
                }
                );
            var result14 = authors.RightJoin(
                books,
                a => a.Id,
                b => b.AuthorID,
                (a, b) => new
                {
                    BookTitle = b.Title,
                    AuthorName = a?.Name ?? "No author"
                }
                );

            #endregion LINQ Queries

            #region Contain()

            var products = Utils.GetProducts();
            var products2 = new List<Utils.product>
            {
                new product() { Name = "Laptop", Price = 1000 },
                new product() { Name = "Smartphone", Price = 700 },
                new product() { Name = "Tablet", Price = 300 },
            };

            bool result15 = products2.Contains(new product() { Name = "Laptop", Price = 1000 }, new ProductComparer());

            var result16 = products.Intersect(products2, new ProductComparer());

            #endregion Contain()

            #region except()

            var Authors = Utils.GetAuthors();
            var retiredAuthors = new List<Author>()
            {
                new Author { Id = 1, Name = "F. Scott Fitzgerald" },
                new Author { Id = 2, Name = "Harper Lee" },
            };
            var result17 = Authors
                .Select(a => a.Name)
                .Except(retiredAuthors.Select(ra => ra.Name))
                .OrderBy(name => name);

            #endregion except()

            #region ofType , Range , Shuffle

            List<object> mixedList = new List<object>
            {
                10,
                "Hello",
                20.5,
                30,
                "World",
                40.7,
                50
            };

            var result18 = mixedList.OfType<double>().Average();

            var result19 = Enumerable.Range(10, 21)
                .Select(n => new { Number = n, Square = n * n });

            var rand = new Random();
            var result20 = Enumerable.Range(1, 10).ToList();

            for (int i = result20.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                Console.WriteLine($"Swapped index {i} ({result20[i]}) with index {j} ({result20[j]})");
                (result20[i], result20[j]) = (result20[j], result20[i]);
            }

            #endregion ofType , Range , Shuffle

            Utils.PrintHeader("Chunk()");

            Utils.PrintEnumerable("result1 - Chunk(2) and Sum", result1);

            Utils.PrintEnumerable("result2 - Chunk(3) and Max", result2);

            Utils.PrintHeader("Take()");

            Utils.PrintEnumerable("result3 - TakeWhile < 30 then TakeLast(2)", result3);

            Utils.PrintEnumerable("result4 - TakeWhile % 15 != 0 then TakeLast(2)", result4);

            Utils.PrintHeader("Skip()");

            Utils.PrintEnumerable("reuslt5 - Skip(2), SkipWhile < 50, SkipLast(1)", reuslt5);

            Utils.PrintEnumerable("reuslt6 - SkipWhile % 9 != 0 then TakeWhile < 20", reuslt6);

            Utils.PrintHeader("Pagination");

            Utils.PrintEnumerable("result7 - Last page with page size 3", result7);

            Utils.PrintHeader("ElementAt() / ElementAtOrDefault()");

            Utils.PrintScalar("result8 - ElementAtOrDefault(200)", result8);

            Utils.PrintHeader("Concat()");

            Utils.PrintEnumerable("result9 - Concat two lists and get distinct", result9);

            Utils.PrintHeader("Union()");

            Utils.PrintEnumerable("reuslt10 - Union of three lists", reuslt10);

            Utils.PrintHeader("LINQ Queries");

            Utils.PrintSequnces("result11 - Join books and authors", result11);

            Utils.PrintSequnces("result12 - GroupJoin authors and books", result12);

            Utils.PrintSequnces("result13 - LeftJoin authors and books", result13);

            Utils.PrintSequnces("result14 - RightJoin authors and books", result14);

            Utils.PrintHeader("Contain()");

            Utils.PrintScalar("result15 - products2.Contains(new product() { Name = \"Laptop\", Price = 1000 })", result15);

            Utils.PrintSequnces("result16 - Intersect products and products2", result16);

            Utils.PrintHeader("Except()");

            Utils.PrintEnumerable("result17 - Authors except retired authors", result17);

            Utils.PrintHeader("OfType, Range, Shuffle");

            Utils.PrintScalar("result18 - Average OfType<double>()", result18);

            Utils.PrintSequnces("result19 - Enumerable.Range with projection", result19);

            Utils.PrintEnumerable("result20 - Shuffled list", result20);
        }
    }
}