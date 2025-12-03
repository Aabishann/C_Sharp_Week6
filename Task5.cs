using System;
using System.Collections.Generic;
using System.Linq;

namespace Week6
{
    public class Task5
    {
        public static void Run()
        {
            // ----------------------- Task 5.1: Aggregation -----------------------

            List<CashierSales> salesData = new List<CashierSales>
            {
                new CashierSales { CashierName = "Asha", Sales = 12000 },
                new CashierSales { CashierName = "Bikash", Sales = 18000 },
                new CashierSales { CashierName = "Srijana", Sales = 15000 },
                new CashierSales { CashierName = "Manoj", Sales = 9000 }
            };

            int totalCashiers = salesData.Count();
            double totalSales = salesData.Sum(s => s.Sales);
            double highestSale = salesData.Max(s => s.Sales);
            double lowestSale = salesData.Min(s => s.Sales);
            double averageSale = salesData.Average(s => s.Sales);

            Console.WriteLine("----- Aggregation Results -----");
            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: {totalSales}");
            Console.WriteLine($"Highest Sale: {highestSale}");
            Console.WriteLine($"Lowest Sale: {lowestSale}");
            Console.WriteLine($"Average Sale: {averageSale}");



            // ----------------------- Task 5.2: Quantifier Operators -----------------------

            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Rohan", Age = 19 },
                new Applicant { Name = "Sita", Age = 22 },
                new Applicant { Name = "Ram", Age = 17 },
                new Applicant { Name = "Anisha", Age = 25 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("\n----- Quantifier Results -----");
            Console.WriteLine($"Any applicant under 18? {anyUnder18}");
            Console.WriteLine($"Are all applicants above 16? {allAbove16}");



            // ----------------------- Task 5.3: Element Operators -----------------------

            List<Song> songs = new List<Song>
            {
                new Song { Title = "Song 1", DurationSec = 180 },
                new Song { Title = "Song 2", DurationSec = 260 },
                new Song { Title = "Song 3", DurationSec = 400 },
                new Song { Title = "Song 4", DurationSec = 90 }
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstAbove4Min = songs.First(s => s.DurationSec > 240); // 4 min = 240 sec
            var safeResult = songs.FirstOrDefault(s => s.DurationSec > 600); // 10 min = 600 sec

            Console.WriteLine("\n----- Element Operator Results -----");
            Console.WriteLine($"First Song: {firstSong.Title}");
            Console.WriteLine($"Last Song: {lastSong.Title}");
            Console.WriteLine($"First song above 4 minutes: {firstAbove4Min.Title}");

            Console.WriteLine("First song above 10 minutes (safe result): " +
                (safeResult?.Title ?? "None"));
        }
    }


    // ----- Supporting Classes -----

    public class CashierSales
    {
        public string CashierName { get; set; }
        public double Sales { get; set; }
    }

    public class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class Song
    {
        public string Title { get; set; }
        public int DurationSec { get; set; }
    }
}
