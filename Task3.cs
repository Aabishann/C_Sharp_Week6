using System;

namespace Week6
{
    public class Task3
    {
        // Task 3.1: Method using built-in Func delegate
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var num in numbers)
            {
                if (condition(num))
                {
                    Console.WriteLine(num);
                }
            }
        }
    }
}
