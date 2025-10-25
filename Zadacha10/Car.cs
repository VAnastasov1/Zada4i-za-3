using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha10
{
    public class Car
    {
        private string marka;
        private string model;
        private string regnumber;
        private int godina;
        private static int carCount = 0;

        public string Marka
        {
            get { return marka; }
            set { marka = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        public string Regnumber
        {
            get { return regnumber; }
            set { regnumber = value; }
        }
        public int Godina
        {
            get { return godina; }
            set { godina = value; }
        }
        public Car (string marka, string model, string regnumber, int godina)
        {
            this.Marka = marka;
            this.Model = model;
            this.Regnumber = regnumber;
            this.Godina = godina;
            carCount++;
        }

        public void DvijaSe()
        {
            Console.WriteLine($"{marka} {model} Brym – brum -brum");
        }
        public void EcologichnaLiEKolata()
        {
            if (godina > 2000)
            { Console.WriteLine("ECO"); }
            else
            { Console.WriteLine("I’m NOT Eco CAR"); }
        }
        public void Predstaviane()
        {
            Console.WriteLine($"Марка: {marka}, Модел: {model}, Регистрационен номер: {regnumber}, Година: {godina}");
        }
        public static void CarCount()
        {
            Console.WriteLine(carCount);
        }

    }
}
