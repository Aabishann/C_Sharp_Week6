using DelegateExample;

namespace Week6
{
    public class Task2_1
    {
        // Task 2.1: Method to calculate final price using a discount delegate
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }
    }
}
