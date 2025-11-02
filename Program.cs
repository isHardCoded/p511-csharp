using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p511
{
    class Human
    {
        public string name;
        public int age;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Human human = new Human();
            human.name = "John";
            human.age = 25;

            Console.WriteLine(human.name);
            Console.WriteLine(human.age);

            Human human2 = new Human();
            human2.name = "Tom";
            human2.age = 28;

            Console.WriteLine(human2.name);
            Console.WriteLine(human2.age);

            // Создать класс Car
            // Создать атрибуты: model, brand, year
            // Создать 5 объектов на основе класса Car
        }
    }

}

