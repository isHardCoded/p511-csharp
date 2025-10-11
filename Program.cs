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
            //// while

            //int count = 6;
            //while(count < 5)
            //{
            //    Console.WriteLine(++count);
            //}

            //// do while
            //do
            //{
            //    Console.WriteLine($"Результат работы do while {++count}");
            //} while (count < 5);

            //// for
            //for (int i = 2; i <= 20; i++)
            //{
            //    Console.WriteLine(i);
            //}

            // foreach
            
            // 1. Вывести в консоль только четные числа от 2 до 20
            for (int i = 2; i <= 20; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }

            // 2. Вывести в консоль сумму чисел от 1 до 10
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i;
            }
            Console.WriteLine(sum);

            Console.Write("Введите сумму вклада: ");
            decimal depositAmount = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Введите количество месяцев: ");
            int months = Convert.ToInt32(Console.ReadLine());

            decimal percent = 0.07m;

            for (int i = 1; i <= months; i++)
            {
                depositAmount += depositAmount * percent;
                Console.WriteLine(depositAmount);
            }
        }
    }

}

