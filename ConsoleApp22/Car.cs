using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Car : Vehicle
    {
        public string Color { get; set; }
        public int DoorsCount { get; set; }
        public string Transmission { get; set; }
        public Car(string brand, string model, int year, double price, string color, int doorsCount, string transmission) : base(brand, model, year, price)
        {
            Color = color;
            DoorsCount = doorsCount;
            Transmission = transmission;
        }

        public void PrintCarInfo ()
        {
            Console.WriteLine("Легковой автомобиль");
            Console.WriteLine(" ");
            PrintVehicleInfo();
            Console.WriteLine($"Цвет: {Color}");
            Console.WriteLine($"Количество дверей: {DoorsCount}");
            Console.WriteLine($"Коробка передач: {Transmission}");
        }
    }
}
