using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int number = int.Parse(Console.ReadLine());
            Console.WriteLine($"Числото просто ли е: false/true {IsPrime(number)}");
            Console.WriteLine($"Числото нечетно ли е: false/true {IsOdd(number)}");


        }
        static bool IsPrime(int number)
        {
            for (int i = 2; i < number; i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        static bool IsOdd(int num)
        {
            if (num % 2 == 0) return false;
            return true;
        }
    }
}
