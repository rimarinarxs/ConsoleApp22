using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Truck : Vehicle
    {
        public double Mileage { get; set; }
        public string FuelType {get; set;}
        public double PayloadCapacity { get; set; }
        public Truck(string brand, string model, int year, double price, double mileage, string fuelType, double payloadCapacity) : base(brand, model, year, price)
        {
            Mileage = mileage;
            FuelType = fuelType;
            PayloadCapacity = payloadCapacity;
        }

        public void PrintTruckInfo()
        {
            Console.WriteLine("Грузовик");
            Console.WriteLine("");
            PrintVehicleInfo();
            Console.WriteLine($"Пробег: {Mileage} км");
            Console.WriteLine($"Тип топлива: {FuelType}");
            Console.WriteLine($"Грузоподъемность: {PayloadCapacity} т");
        }
    }
}
