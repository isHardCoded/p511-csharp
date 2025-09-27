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
            // Имя: John
            // Фамилия: Doe
            // Возраст: 25
            // Зарплата: 25.500
            // Пол: М

            string name = "John";
            string lastName = "Doe";
            int age = 25;
            double salary = 25.500;
            char gender = 'A';

            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Фамилия: {lastName}");
            Console.WriteLine($"Возраст: {age}");
            Console.WriteLine($"Зарплата: {salary}");
            Console.WriteLine($"Пол: {gender}");
        }
    }

}

