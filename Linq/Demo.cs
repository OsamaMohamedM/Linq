namespace Linq
{
    public static class Demo
    {
        public static void DemoAllFunctions()
        {
            #region Task 1: Basic Filtering and Selection

            // -- DEMO 1: from ... where ... select --
            // Usage: This is the classic LINQ query syntax, which allows you to write
            // database-style queries against in-memory collections. It's used to select elements
            // from a collection that meet a specific condition.
            // Syntax: from <variable> in <collection> where <condition> select <variable>
            /*
                var result = from student in students
                             where student.age > 15
                             select student;
            */

            // -- DEMO 2: FirstOrDefault --
            // Usage: Retrieves the very first element in a sequence that satisfies a given
            // condition. If no element is found, it returns a default value for the element's type
            // (e.g., null for objects, 0 for integers) instead of throwing an error.
            // Syntax: collection.FirstOrDefault(predicate);
            /*
                var result = students.FirstOrDefault(s => s.age < 23);
            */

            // -- DEMO 3: Last / LastOrDefault --
            // Usage: Retrieves the very last element in a sequence that satisfies a condition.
            // `Last` will throw an exception if the sequence is empty or no element is found,
            // whereas `LastOrDefault` will return a default value in those cases.
            // Syntax: collection.Last(predicate); collection.LastOrDefault(predicate);
            /*
                var result = students.Last(s => s.age > 20);
            */

            // -- DEMO 4: Find / FindAll --
            // Usage: These are specialized methods for the List<T> class. `Find` scans the list and
            // returns the first element that matches the predicate. `FindAll` scans the entire list
            // and returns a new list containing all elements that match the predicate.
            // Syntax: list.Find(predicate); list.FindAll(predicate);

            // var result = students.Find(s => s.id == 3);

            #endregion Task 1: Basic Filtering and Selection

            #region Task 2: Ordering, Aggregation, and Projection

            // -- DEMO 5: OrderBy / OrderByDescending / ThenBy / ThenByDescending --
            // Usage: Used to sort a collection. `OrderBy` or `OrderByDescending` applies a primary
            // sort rule. `ThenBy` or `ThenByDescending` can be chained to apply secondary sorting
            // rules for when the primary values are equal.
            // Syntax: collection.OrderBy(keySelector).ThenBy(secondaryKeySelector);
            /*
                var result = books.OrderBy(b => b.Author).ThenByDescending(b => b.Copies);
            */

            // -- DEMO 6: All / Any --
            // Usage: These methods return a boolean value. `All` checks if every single element in
            // a sequence satisfies a given condition. `Any` checks if at least one element
            // satisfies the condition.
            // Syntax: collection.All(predicate); collection.Any(predicate);
            /*
                var result = books.All(b => b.Copies > 5);
            */

            // -- DEMO 7: Append / Prepend --
            // Usage: Creates a new sequence by adding a single element to the end (`Append`) or the
            // beginning (`Prepend`) of an existing sequence.
            // Syntax: collection.Append(element); collection.Prepend(element);
            /*
                var result = books.Append(newBook).ToList();
            */

            // -- DEMO 8: Sum / Count / Average / Max / Min --
            // Usage: These are aggregation methods that perform mathematical operations on a
            // sequence of numeric values. They can compute the total sum, the number of elements,
            // the average value, or the highest/lowest value.
            // Syntax: collection.Sum(selector); collection.Count(predicate); collection.Average(selector);
            /*
                var totalCopies = books.Sum(b => b.Copies);
            */

            // -- DEMO 9: Aggregate --
            // Usage: A powerful and flexible method that applies a custom function to accumulate a
            // single result from a sequence. It can be used for a wide variety of calculations,
            // like summing values, calculating a product, or building a string.
            // Syntax: collection.Aggregate(seed, (accumulator, current) => ...);
            /*
                var sum = numbers.Aggregate(0, (acc, n) => acc + n);
            */

            // -- DEMO 10: Select / SelectMany --
            // Usage: Used for projection. `Select` transforms each element of a sequence into a new
            // form. `SelectMany` is used when each element of the original sequence can be
            // projected into a sub-sequence, and it flattens all the sub-sequences into a single,
            // combined sequence.
            // Syntax: collection.Select(selector); collection.SelectMany(selector);
            /*
                var titles = books.Select(b => b.Title);
            */

            // -- DEMO 11: Distinct / DistinctBy --
            // Usage: Removes duplicate values from a sequence. `Distinct` uses the default equality
            // comparer for the elements. `DistinctBy` allows you to specify a key (a property of
            // the element) to determine uniqueness.
            // Syntax: collection.Distinct(); collection.DistinctBy(keySelector);
            /*
                var uniqueAuthors = books.Select(b => b.Author).Distinct();
            */

            // -- DEMO 12: GroupBy / ToLookup --
            // Usage: `GroupBy` organizes elements of a sequence into groups, where each group
            // shares a common key. `ToLookup` does the same but creates a `Lookup` object, which is
            // like a dictionary where each key maps to a collection of values. `GroupBy` uses
            // deferred execution, while `ToLookup` executes immediately.
            // Syntax: collection.GroupBy(keySelector); collection.ToLookup(keySelector);
            /*
                var booksByAuthor = books.GroupBy(b => b.Author);
            */

            #endregion Task 2: Ordering, Aggregation, and Projection

            #region Task 3: Partitioning, Set Operations, and Joins

            // -- DEMO 13: Chunk --
            // Usage: Breaks a single large sequence into multiple smaller sequences (chunks) of a
            // specified maximum size. This is useful for processing data in batches.
            // Syntax: collection.Chunk(size);
            /*
                var chunks = numbers.Chunk(10);
            */

            // -- DEMO 14: Take / TakeLast / TakeWhile --
            // Usage: These methods select a subset of elements from a sequence. `Take` gets the
            // first N elements. `TakeLast` gets the final N elements. `TakeWhile` gets elements
            // from the beginning until an element fails to meet a condition.
            // Syntax: collection.Take(count);
            /*
                var firstFive = numbers.Take(5);
            */

            // -- DEMO 15: Skip / SkipLast / SkipWhile --
            // Usage: These methods bypass a subset of elements and return the rest. `Skip` ignores
            // the first N elements. `SkipLast` ignores the final N elements. `SkipWhile` ignores
            // elements from the beginning as long as a condition is true.
            // Syntax: collection.Skip(count);
            /*
                var allButFirstFive = numbers.Skip(5);
            */

            // -- DEMO 16: ElementAt / ElementAtOrDefault --
            // Usage: Retrieves the element at a specific zero-based index in a sequence.
            // `ElementAt` throws an exception if the index is out of bounds, while
            // `ElementAtOrDefault` returns a default value instead.
            // Syntax: collection.ElementAt(index);
            /*
                var tenthElement = numbers.ElementAt(9);
            */

            // -- DEMO 17: Concat / Union --
            // Usage: Used to combine two sequences. `Concat` simply appends the second sequence to
            // the first. `Union` also combines them, but it additionally removes any duplicate
            // elements, resulting in a sequence of unique values.
            // Syntax: first.Concat(second); first.Union(second);
            /*
                var combined = listA.Union(listB);
            */

            // -- DEMO 18: Join / GroupJoin --
            // Usage: Combines two sequences based on a common key. `Join` performs an inner join,
            // meaning it only returns pairs of elements that have a matching key in both sequences.
            // `GroupJoin` is like a left outer join; it returns all elements from the first
            // sequence and groups the matching elements from the second sequence.
            // Syntax: outer.Join(inner, outerKey, innerKey, resultSelector);
            /*
                var joinedData = authors.Join(books, a => a.Id, b => b.AuthorID, (a, b) => new { a.Name, b.Title });
            */

            // -- DEMO 19: Intersect / Except --
            // Usage: These are set operations. `Intersect` returns only the elements that exist in
            // both sequences. `Except` returns the elements from the first sequence that do not
            // exist in the second sequence.
            // Syntax: first.Intersect(second); first.Except(second);
            /*
                var commonItems = listA.Intersect(listB);
            */

            // -- DEMO 20: OfType --
            // Usage: Filters a collection to return only the elements that are of a specific data
            // type. This is useful when you have a collection containing mixed object types (e.g.,
            // a `List<object>`).
            // Syntax: mixedCollection.OfType<TypeName>();
            /*
                var allIntegers = mixedList.OfType<int>();
            */

            // -- DEMO 21: Enumerable.Range --
            // Usage: A simple way to generate a sequence of consecutive integer numbers within a
            // specified range, without having to create a list or array manually.
            // Syntax: Enumerable.Range(start, count);
            /*
                var oneToHundred = Enumerable.Range(1, 100);
            */

            #endregion Task 3: Partitioning, Set Operations, and Joins
        }
    }
}