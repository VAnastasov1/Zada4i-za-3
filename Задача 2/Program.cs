using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;


            Console.WriteLine("Въведете радиуса на цилиндъра :");
            double r = double.Parse(Console.ReadLine());

            Console.WriteLine("Въведете височината на цилиндъра :");
            double h = double.Parse(Console.ReadLine());

            double lice = 2 * Math.PI * r * r + 2 * Math.PI * r * h;
            double obem = Math.PI * r * r * h;

            Console.WriteLine($"Лицето на цилиндъра е: {lice}");
            Console.WriteLine($"Обемът на цилиндъра е: {obem}");
        }
    }
}
