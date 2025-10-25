using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p511
{
    internal class Program
    {
        static void PrintRectangle(int width, int height)
        { 
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        static long Factorial(int n)
        {
            if (n < 0) return -1;

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        static int Cube(int n)
        {
            return n * n * n;
        }

        static int Max(int a, int b)
        {
            return (a > b) ? a : b;
        }

        static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static bool IsPositive(int number)
        {
            return number > 0;
        }

        static void FindMinMax(int[] array)
        {
            int max = array[0];
            int min = array[0];

            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                {
                    max = array[i];
                    maxIndex = i;
                }

                if (array[i] < min)
                {
                    min = array[i];
                    minIndex = i;
                }
            }

            Console.WriteLine($"Max: {max}[{maxIndex}]");
            Console.WriteLine($"Min: {min}[{minIndex}]");

        }

        static void Main(string[] args)
        {

            Console.ReadKey();
        }
    }
}

