using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Въведи числото a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Въведи числото b: ");
            int b = int.Parse(Console.ReadLine());

            List<int> numbers = new List<int>();
            if (a <= b)
            {
                for (int i = a; i <= b; i++)
                    numbers.Add(i);
            }
            else
            {
                for (int i = a; i >= b; i--)
                    numbers.Add(i);
            }

            Console.WriteLine("Списък от числа: " + string.Join(", ", numbers));

            Console.WriteLine($"Сумата е: {Izchisleniq.Sum(numbers)}");
            Console.WriteLine($"Произведението е: {Izchisleniq.Product(numbers)}");

            List<int> primes = Izchisleniq.GetPrimes(numbers);
            Console.WriteLine("Прости числа в диапазона: " + (primes.Count > 0 ? string.Join(", ", primes) : "няма"));
        }
    }
}
