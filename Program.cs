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
            string s = "Hello World";

            // Находит подстроку в строке
            bool hasHello = s.Contains("Hello");
            Console.WriteLine(hasHello);

            // Определяет начало подстроки в строке
            bool starts = s.StartsWith("He");
            Console.WriteLine(starts);

            // Определяет конец подстроки в строке
            bool ends = s.EndsWith("lo");
            Console.WriteLine(ends);

            // Возвращает индекс первого вхождения подстроки
            int index = s.IndexOf("фыфячсячс");
            Console.WriteLine(index);

            // Вставка подстроки
            string newStr = s.Insert(5, " World");
            Console.WriteLine(newStr);

            // Удаление подстроки
            string removedStr = s.Remove(5, 7);
            Console.WriteLine(removedStr);
        }
    }

}

