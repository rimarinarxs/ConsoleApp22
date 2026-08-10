using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Motorcycle : Vehicle
    {
        public string Type {  get; set; }
        public int MaxSpeed { get; set; }
        public string DriveType {  get; set; }
        public Motorcycle(string brand, string model, int year, double price, string type,  int maxSpeed, string driveType) : base(brand, model, year, price)
        {
            MaxSpeed = maxSpeed;
            DriveType = driveType;
            Type = type;
        }

        public void PrintMotorcycleInfo()
        {
            Console.WriteLine("Мотоцикл");
            Console.WriteLine("");
            PrintVehicleInfo();
            Console.WriteLine($"Тип двигателя: {Type}");
            Console.WriteLine($"Максимальная скорость: {MaxSpeed}");
            Console.WriteLine($"Привод: {DriveType}");
        }
    }
}
