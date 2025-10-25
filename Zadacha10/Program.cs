using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Car car1 = new Car("Opel", "Astra", "PB 5852 A", 2005);
            Car car2 = new Car("Toyota", "Corolla", "CA 1234 KS", 2010);
            Car car3 = new Car("Volkswagen", "Golf", "CB 5678 HT", 1998);
            List<Car> cars = new List<Car> { car1, car2, car3 };
            foreach (Car car in cars)
            {
                car.Predstaviane();
                car.DvijaSe();
                car.EcologichnaLiEKolata();
                Console.WriteLine();
            }

            Console.Write("Брой на колите: ");
            Car.CarCount();

        }
    }
}
