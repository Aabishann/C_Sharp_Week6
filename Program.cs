using System;
using DelegateExample;

namespace Week6
{
    class Program
    {
        static void Main(string[] args)
        {
           // =====================================================
            //                     TASK 1
            // =====================================================
            Console.WriteLine("===== RECTANGLE DETAILS =====");
            Rectangle rect = new Rectangle
            {
                Length = 10,
                Breadth = 15
            };

            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine($"Area: {rect.GetArea()}");
            Console.WriteLine($"Perimeter: {rect.GetPerimeter()}");
            Console.WriteLine();


            // =====================================================
            //                     TASK 2
            // =====================================================
            Console.WriteLine("===== TASK 1: Using Calculate Delegate =====");

            Calculate calc;

            // Using Add method from Task1Methods class
            calc = Task1Methods.Add;
            Console.WriteLine($"Addition: {calc(10, 5)}");

            // Using Subtract method from Task1Methods class
            calc = Task1Methods.Subtract;
            Console.WriteLine($"Subtraction: {calc(10, 5)}");

            Console.WriteLine();

            
            Console.WriteLine("===== TASK 2: DiscountStrategy Delegate =====");

            double originalPrice = 1000.0;
            DiscountStrategy discount;

            // Festival discount
            discount = Discounts.FestivalDiscount;
            Console.WriteLine($"Festival Discount Price: {discount(originalPrice)}");

            // Seasonal discount
            discount = Discounts.SeasonalDiscount;
            Console.WriteLine($"Seasonal Discount Price: {discount(originalPrice)}");

            // No discount
            discount = Discounts.NoDiscount;
            Console.WriteLine($"No Discount Price: {discount(originalPrice)}");

            Console.WriteLine();


            // =====================================================
            //                     TASK 2.2
            // =====================================================
            Console.WriteLine("===== TASK 2.2: Passing Discount Method to CalculateFinalPrice =====");

            Console.WriteLine("Final Price (Festival): " +
                Task2_1.CalculateFinalPrice(originalPrice, Discounts.FestivalDiscount));

            Console.WriteLine("Final Price (Seasonal): " +
                Task2_1.CalculateFinalPrice(originalPrice, Discounts.SeasonalDiscount));

            Console.WriteLine("Final Price (No Discount): " +
                Task2_1.CalculateFinalPrice(originalPrice, Discounts.NoDiscount));

            Console.WriteLine();


            // =====================================================
            //                     TASK 2.3
            // =====================================================
            Console.WriteLine("===== TASK 2.3: Lambda Discount =====");

            Console.WriteLine("Final Price (Lambda 30% Off): " +
                Task2_1.CalculateFinalPrice(originalPrice, price => price * 0.7));

            Console.WriteLine();


            // =====================================================
            //                     TASK 3
            // =====================================================
            Console.WriteLine("===== TASK 3: Number Filtering Using Predicate =====");

            int[] nums = { 5, 10, 12, 3, 20, 7, 15 };

            Console.WriteLine("\nEven Numbers:");
            Task3.ProcessNumbers(nums, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            Task3.ProcessNumbers(nums, n => n > 10);

            Console.WriteLine();


            // =====================================================
            //                     TASK 4
            // =====================================================
            Console.WriteLine("===== TASK 4 =====");
            Task4.Run();
            Console.WriteLine();


            // =====================================================
            //                     TASK 5
            // =====================================================
            Console.WriteLine("===== TASK 5 =====");
            Task5.Run();
            Console.WriteLine();


            // =====================================================
            //                     TASK 6
            // =====================================================
            Console.WriteLine("===== TASK 6 =====");
            Task6.Run();
            Console.WriteLine();

        }


        
    }
}
