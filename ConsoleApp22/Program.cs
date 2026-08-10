namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car[] cars =
            {
                new Car("BMW", "M5", 2021, 25000, "черный", 4, "автоматическая"),
                new Car("Lamborgini", "Urus", 2023, 260000, "фиолетовый", 2, "автоматическая"),
                new Car("Kia", "Rio", 2020, 48000, "Красный", 4, "механическая"), 
                new Car("Toyota", "Camry", 2022, 59000, "белый", 4, "автоматическая")
            };
            Truck[] trucks =
            {
                new Truck("KamAZ", "54091", 2022, 120000, 75, "Дизель", 3.5),
                new Truck("Volvo", "FH16", 2021, 194800, 67, "СПГ", 2),
                new Truck("MAN", "TGX", 2020, 204390, 87, "КПГ", 1.8)
            };

            Motorcycle[] motorcycles =
            {
                new Motorcycle("Yamaha", "MT-07", 2022, 96000, "Двухтактный", 100, "цепной"), 
                new Motorcycle("Honda", "CBR600RR", 2021, 101000, "Четырехтактный", 94, "ременной"), 
                new Motorcycle("Ural", "Gear Up", 2020, 75000, "Двухтактный", 87, "карданный")
            };

            Customer[] customers =
            {
                new Customer("Иванов Иван Иванович", "+7 900 111 22 33", "Москва, ул.Ленина,д.10"), 
                new Customer("Петрова Анна Сергеевна", "+7 901 444 55 66", "Казань, ул.Победы, д.25"),
                new Customer("Сидоров Максим Олегович", "+7 902 777 88 99", "Тюмень, ул.Мира, д.7")
            };
            
        }

        static void PrintAboutCar(Car car)
        {
            car.PrintCarInfo();
        }


    }
    
}
