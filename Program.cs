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

        static int CountPrime(int[] array)
        {
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] <= 1) continue;
                if (array[i] == 2) count++;
                if (array[i] % 2 == 0) continue;

                if (array[i] % i == 0)
                {
                    continue;
                }
                
                count++;
            }          
            return count;
        }

        // [1, 2, 3, 4, 5, 6] => 3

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

        static int[] ReverseArray(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                int temp = array[left];
                array[left] = array[right];
                array[right] = temp;
                left++;
                right--;
            }

            return array;
        }

        static int[] SortArray(int[] array, bool flag = false)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    bool condition = flag == true ? (array[j] < array[j + 1]) : (array[j] > array[j + 1]);

                    if (condition)
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }               
                }
            }
            return array;
        }

        static void Main(string[] args)
        {
            int[] array = { 5, 1, 4, 2, 8 };
            int[] sortedArray = SortArray(array, true);

            foreach(int element in sortedArray)
            {
                Console.Write(element);
            }

            Console.ReadKey();
        }
    }
}

