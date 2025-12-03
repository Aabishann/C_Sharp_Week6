using System;

namespace DelegateExample
{
    // ---------- Task 1 Delegate ----------
    public delegate int Calculate(int a, int b);

    // ---------- Task 2 Delegate ----------
    public delegate double DiscountStrategy(double price);

    // ---------- Task 1 Methods ----------
    public class Task1Methods
    {
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;
    }

    // ---------- Task 2 Discount Strategies ----------
    public class Discounts
    {
        public static double FestivalDiscount(double price) => price * 0.8;
        public static double SeasonalDiscount(double price) => price * 0.9;
        public static double NoDiscount(double price) => price;
    }
}
