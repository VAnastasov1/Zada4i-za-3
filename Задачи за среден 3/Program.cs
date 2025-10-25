using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задачи_за_среден_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //Zadacha 3
            int number1 = 3;
            Console.WriteLine($"Цифрата на стотиците е: {number1}");
            int number2 = 4;
            Console.WriteLine($"Цифрата на десетиците е: {number2}");
            int number3 = 5;
            Console.WriteLine($"Цифрата на единиците е: {number3}");

            //за 4 и 5
            Console.WriteLine("За 4 и 5");
            Console.Write($"Цифрата на стотиците е: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write($"Цифрата на десетиците е: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.Write($"Цифрата на единиците е: ");
            int num3 = int.Parse(Console.ReadLine());
        }
    }
}
