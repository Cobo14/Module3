using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Module3_DataHandling
{
    class Program
    {
        static void Main(string[] args)
        {
            // 21. Array cu 10 numere și suma
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int sum = numbers.Sum();
            Console.WriteLine("21. Suma array-ului: " + sum);

            // 22. Listă de studenți și afișare promovați
            List<Student> students = new List<Student>
            {
                new Student("Ana", 8),
                new Student("Ion", 4),
                new Student("Maria", 9),
                new Student("Paul", 5)
            };

            Console.WriteLine("\n22. Studenți promovați:");
            foreach (var s in students.Where(s => s.Grade >= 5))
            {
                Console.WriteLine($"{s.Name} - Nota: {s.Grade}");
            }

            // 23. Tuple – returnare mai multe valori
            var result = CalculateStats(numbers);
            Console.WriteLine($"\n23. Min: {result.min}, Max: {result.max}, Medie: {result.average}");

            // 24. Inversare string
            string text = "Visual Studio";
            Console.WriteLine("\n24. String inversat: " + ReverseString(text));

            // 25. Validare email cu Regex
            string email = "test@email.com";
            Console.WriteLine("\n25. Email valid: " + IsValidEmail(email));

            // 26. Data curentă formatată
            Console.WriteLine("\n26. Data curentă: " + DateTime.Now.ToString("dd-MM-yyyy"));

            // 27. Diferență dintre două date
            DateTime date1 = new DateTime(2024, 1, 1);
            DateTime date2 = DateTime.Now;
            TimeSpan difference = date2 - date1;
            Console.WriteLine("\n27. Diferența în zile: " + difference.Days);

            // 28. Dictionary – catalog produse
            Dictionary<int, string> products = new Dictionary<int, string>
            {
                {1, "Laptop"},
                {2, "Telefon"},
                {3, "Tabletă"}
            };

            Console.WriteLine("\n28. Catalog produse:");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Key} - {p.Value}");
            }

            // 29. LINQ: filtrare, sortare, agregare
            List<int> prices = new List<int> { 100, 250, 50, 400, 150 };

            Console.WriteLine("\n29. LINQ:");

            // Filtrare
            var filtered = prices.Where(p => p > 100);
            Console.WriteLine("Filtrate (>100): " + string.Join(", ", filtered));

            // Sortare
            var sorted = prices.OrderBy(p => p);
            Console.WriteLine("Sortate: " + string.Join(", ", sorted));

            // Agregare
            Console.WriteLine("Count: " + prices.Count);
            Console.WriteLine("Sum: " + prices.Sum());
            Console.WriteLine("Average: " + prices.Average());

            Console.ReadKey();
        }

        // 23. Tuple method
        static (int min, int max, double average) CalculateStats(int[] values)
        {
            return (values.Min(), values.Max(), values.Average());
        }

        // 24. Inversare string
        static string ReverseString(string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        // 25. Validare email Regex
        static bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
    }

    class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }

        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
        }
    }
}
