namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("BMW", "M5", 2021, 25000, "черный", 4, "автоматическая");
            PrintAboutCar(car1);
            Console.WriteLine(" ");
            Car car2 = new Car("Lamborgini", "Urus", 2023, 260000, "фиолетовый", 2, "автоматическая");

            Console.WriteLine("Меню:");
            Console.WriteLine();
            
        }

        static void PrintAboutCar(Car car)
        {
            car.PrintCarInfo();
        }


    }
    
}
