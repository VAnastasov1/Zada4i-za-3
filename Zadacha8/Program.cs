using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1 = int.Parse(Console.ReadLine());
            int count = 0;
            int positive = 0;
            int negative = 0;
            while (num1 != 0)
            {
                num1= int.Parse(Console.ReadLine());
                count++;
                if (num1 >= 0)
                { positive++; }
                else
                { negative++; } 
            }

            Console.WriteLine("Count: " + count);
            Console.WriteLine("Positive: " + positive);
            Console.WriteLine("Negative: " + negative);
        }
    }
}
