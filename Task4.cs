using System;
using System.Collections.Generic;
using System.Linq;

namespace Week6
{
    public class Task4
    {
        public static void Run()
        {
            // ----------------------- Task 4.1: Selecting / Projection -----------------------

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // LINQ to square each number
            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var sq in squaredNumbers)
                Console.WriteLine(sq);


            // ----------------------- Task 4.2: Filtering (Where) -----------------------

            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Beginner", Price = 800 },
                new Book { Title = "Advanced C#", Price = 1500 },
                new Book { Title = "LINQ Mastery", Price = 1200 },
                new Book { Title = "Basic Programming", Price = 500 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("\nPremium Books (Price > 1000):");
            foreach (var book in premiumBooks)
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");


            // ----------------------- Task 4.3: Sorting (OrderBy) -----------------------

            List<Student> students = new List<Student>
            {
                new Student { Name = "Prakash" },
                new Student { Name = "Aarav" },
                new Student { Name = "Sita" },
                new Student { Name = "Bishal" },
                new Student { Name = "Nirajan" },
             
            };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("\nStudents Sorted Alphabetically:");
            foreach (var s in sortedStudents)
                Console.WriteLine(s.Name);
        }
    }

    // ----- Supporting Classes -----

    public class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    public class Student
    {
        public string Name { get; set; }
    }
}
