namespace Linq
{
    internal class Utils
    {
        public static List<Student> getStudents()
        {
            return new List<Student>()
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
        }

        public static List<BookWithAuthorId> GetBooksWithAuthorId()
        {
            return new List<BookWithAuthorId> {
                new BookWithAuthorId { Title = "The Great Gatsby", AuthorID = 1, Copies = 1925 },
                new BookWithAuthorId { Title = "To Kill a Mockingbird", AuthorID = 2, Copies = 1960 },
                new BookWithAuthorId { Title = "1984", AuthorID = 3, Copies = 1949 },
                new BookWithAuthorId { Title = "Pride and Prejudice", AuthorID = 4, Copies = 1813 },
                new BookWithAuthorId { Title = "The Catcher in the Rye", AuthorID = 5, Copies = 1951 },
                new BookWithAuthorId { Title = "The Hobbit", AuthorID = 6, Copies = 1937 },
                new BookWithAuthorId { Title = "Fahrenheit 451", AuthorID = 7, Copies = 1953 },
                new BookWithAuthorId { Title = "Moby", AuthorID = 8, Copies = 1851 },
                new BookWithAuthorId { Title = "War and Peace", AuthorID = 9, Copies = 1869 },
                new BookWithAuthorId { Title = "The Odyssey", AuthorID = 10, Copies = 1900 },
                new BookWithAuthorId { Title = "The Divine Comedy", AuthorID = 2, Copies = 1320 },
                new BookWithAuthorId { Title = "Hamlet", AuthorID = 3, Copies = 1603 },
                new BookWithAuthorId { Title = "The Brothers Karamazov", AuthorID = 4, Copies = 1880 },
                new BookWithAuthorId { Title = "Crime and Punishment", AuthorID = 5, Copies = 1866 },
                new BookWithAuthorId { Title = "Brave New World", AuthorID = 1, Copies = 1932 },
                new BookWithAuthorId { Title = "Jane Eyre", AuthorID = 2, Copies = 1847 },
                new BookWithAuthorId { Title = "Linq Eyre", AuthorID = 3, Copies = 1847 },
            };
        }

        public static List<BookWithAuthorName> GetBookWithAuthorNames()
        {
            return new List<BookWithAuthorName> {
                new BookWithAuthorName { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Copies = 1925 },
                new BookWithAuthorName { Title = "To Kill a Mockingbird", Author = "Harper Lee", Copies = 1960 },
                new BookWithAuthorName { Title = "1984", Author = "George Orwell", Copies = 1949 },
                new BookWithAuthorName { Title = "Pride and Prejudice", Author = "Jane Austen", Copies = 1813 },
                new BookWithAuthorName { Title = "The Catcher in the Rye", Author = "J.D. Salinger", Copies = 1951 },
                new BookWithAuthorName { Title = "The Hobbit", Author = "J.R.R. Tolkien", Copies = 1937 },
                new BookWithAuthorName { Title = "Fahrenheit 451", Author = "Ray Bradbury", Copies = 1953 },
                new BookWithAuthorName { Title = "Moby", Author = "Herman Melville", Copies = 1851 },
                new BookWithAuthorName { Title = "War and Peace", Author = "Leo Tolstoy", Copies = 1869 },
                new BookWithAuthorName { Title = "The Odyssey", Author = "Homer", Copies = 1900 },
                new BookWithAuthorName { Title = "The Divine Comedy", Author = "Dante Alighieri", Copies = 1320 },
                new BookWithAuthorName { Title = "Hamlet", Author = "William Shakespeare", Copies = 1603 },
                new BookWithAuthorName { Title = "The Brothers Karamazov", Author = "Fyodor Dostoevsky", Copies = 1880 },
                new BookWithAuthorName { Title = "Crime and Punishment", Author = "Fyodor Dostoevsky", Copies = 1866 },
                new BookWithAuthorName { Title = "Brave New World", Author = "Aldous Huxley", Copies = 1932 },
                new BookWithAuthorName { Title = "Jane Eyre", Author="Charlotte Brontë", Copies = 1847 },
                new BookWithAuthorName { Title = "Linq Eyre", Author="Charlotte Brontë", Copies = 1847 },
            };
        }

        public static List<Author> GetAuthors()
        {
            return new List<Author>() {
             new Author { Id = 1, Name = "F. Scott Fitzgerald" },
                new Author { Id = 2, Name = "Harper Lee" },
                new Author { Id = 3, Name = "George Orwell" },
                new Author { Id = 4, Name = "Jane Austen" },
                new Author { Id = 5, Name = "J.D. Salinger" },
                new Author { Id = 6, Name = "J.R.R. Tolkien" },
                new Author { Id = 7, Name = "Ray Bradbury" },
                new Author { Id = 8, Name = "Herman Melville" },
                new Author { Id = 9, Name = "Leo Tolstoy" },
                new Author { Id = 10, Name = "Homer" },
            };
        }

        public static List<product> GetProducts()
        {
            return new List<product>()
            {
                new product() { Name = "Laptop", Price = 1000 },
                new product() { Name = "Smartphone", Price = 700 },
                new product() { Name = "Tablet", Price = 300 },
                new product() { Name = "Monitor", Price = 200 },
                new product() { Name = "Keyboard", Price = 50 },
            };
        }

        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + title + " ===");
        }

        public static void PrintScalar(string label, object value)
        {
            Console.WriteLine($"{label}: {value}");
            Console.WriteLine("\n\n\n");
        }

        public static void PrintEnumerable<T>(string label, IEnumerable<T> seq)
        {
            var items = seq is null ? "null" : string.Join(", ", seq);
            Console.WriteLine($"{label}: [{items}]");
            Console.WriteLine("\n\n\n");
        }

        public static void PrintSequnces<T>(string label, IEnumerable<T> books)
        {
            Console.WriteLine(label + ":");
            foreach (var b in books)
                Console.WriteLine("  - " + b);
            Console.WriteLine("\n\n\n");
        }

        internal class BookWithAuthorName
        {
            public string Author { get; set; }
            public int Copies { get; set; }
            public string Title { get; set; }

            public override string ToString() => $"{Title} by {Author} ({Copies})";
        }

        internal class BookWithAuthorId
        {
            public int AuthorID { get; set; }
            public int Copies { get; set; }
            public string Title { get; set; }

            public override string ToString() => $"{Title} by {AuthorID} ({Copies})";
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

        internal class Author
        {
            public string Name { get; set; }
            public int Id { get; set; }
        }

        internal class product
        {
            public string Name { get; set; }
            public int Price { get; set; }
        }

        internal class ProductComparer : IEqualityComparer<Utils.product>
        {
            public bool Equals(Utils.product x, Utils.product y)
            {
                if (x == null || y == null)
                    return false;

                return x.Name == y.Name && x.Price == y.Price;
            }

            public int GetHashCode(Utils.product obj)
            {
                if (obj == null)
                    return 0;

                return obj.Name.GetHashCode() ^ obj.Price.GetHashCode();
            }
        }
    }
}