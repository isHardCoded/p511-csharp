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
            string[] names = { "Bob", "John", "Tom", "Tim", "Sam", "Jim" };

            Console.WriteLine($"Длина массива: {names.Length}");
            Console.WriteLine($"Размерность массива: {names.Rank}");
            Console.WriteLine($"{names.LongLength}");

            // CopyTo()
            // Clone()
            // SetValue()
            // GetValue()

            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {names[i]}");
            }
        }
    }

}

