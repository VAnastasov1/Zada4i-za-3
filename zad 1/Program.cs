using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Enter integer a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter integer b: ");
            int b = int.Parse(Console.ReadLine());
            List<int> numbers = new List<int>();
            if (a <= b)
            {
                for (int i = a; i <= b; i++)
                {
                    numbers.Add(i);
                }
            }
            else
            {
                for (int i = a; i >= b; i--)
                {
                    numbers.Add(i);
                }
            }
            Console.WriteLine($"Sum: {CalculateSum(numbers)}");
            Console.WriteLine($"Product: {CalculateProduct(numbers)}");
            Console.WriteLine("Prime numbers in the range:");
            PrintPrimeNumbers(numbers);
        }

        static int CalculateSum(List<int> numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum += number;
            }
            return sum;
        }
        static long CalculateProduct(List<int> numbers)
        {
            long product = 1;
            foreach (int number in numbers)
            {
                product *= number;
            }
            return product;
        }
        static void PrintPrimeNumbers(List<int> numbers)
        {
            foreach (int number in numbers)
            {
                if (IsPrime(number))
                {
                    Console.Write(number);
                }
            }
            Console.WriteLine();
        }
        static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

    }
}
