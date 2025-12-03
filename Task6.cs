using System;
using System.Collections.Generic;
using System.Linq;

namespace Week6
{
    public class Task6
    {
        public static void Run()
        {
            // ----------------------- List of Tour Bookings -----------------------

            List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Aarav", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Priya", Destination = "Bangkok", Price = 25000, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Ramesh", Destination = "Dubai", Price = 45000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Kritika", Destination = "Chitwan", Price = 12000, DurationInDay = 4, IsInternational = false },
                new TourBooking { CustomerName = "Sanjay", Destination = "Singapore", Price = 30000, DurationInDay = 7, IsInternational = true }
            };



            // ----------------------- Filtering -----------------------

            var filteredTours = bookings
                .Where(b => b.Price > 10000)           // Tours above Rs. 10,000
                .Where(b => b.DurationInDay > 4);      // Duration > 4 days



            // ----------------------- Transform (Projection) -----------------------

            var projectedTours = filteredTours
                .Select(b => new TourSummary
                {
                    CustomerName = b.CustomerName,
                    Destination = b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    Price = b.Price
                });



            // ----------------------- Sorting -----------------------

            // Domestic first, then International
            // Then sort by Price (ascending)
            var sortedTours = projectedTours
                .OrderBy(t => t.Category)      // "Domestic" < "International"
                .ThenBy(t => t.Price);



            // ----------------------- Display -----------------------

            Console.WriteLine("===== TOUR SUMMARY REPORT =====\n");

            foreach (var tour in sortedTours)
            {
                Console.WriteLine($"Customer: {tour.CustomerName}");
                Console.WriteLine($"Destination: {tour.Destination}");
                Console.WriteLine($"Category: {tour.Category}");
                Console.WriteLine($"Price: Rs. {tour.Price}");
                Console.WriteLine("---------------------------------\n");
            }
        }
    }



    // ----------------------- Supporting Classes -----------------------

    public class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }

    public class TourSummary
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public string Category { get; set; }  // International / Domestic
        public double Price { get; set; }
    }
}
