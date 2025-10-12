using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p511
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, -5 };

            int min = numbers.Min();
            int max = numbers.Max();
            int sum = numbers.Sum();
            int countNumbers = numbers.Count();
            double avg = numbers.Average();

            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {avg}");
            Console.WriteLine($"Count: {countNumbers}");
        }
    }

}

