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

            int choice;
            do
            {
                Console.WriteLine(" ----- Система управления автосалоном ----- ");
                Console.WriteLine("1. Показать автомобили");
                Console.WriteLine("2. Показать грузовики");
                Console.WriteLine("3. Показать мотоциклы");
                Console.WriteLine("4. Показать список покупателей");
                Console.WriteLine("5. Показать всю информацию");
                Console.WriteLine("0. Выход");
                Console.WriteLine(" ");
                Console.WriteLine("Выберите пункт меню:");

                choice = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine();

                if (choice == 1)
                {
                    PrintCars(cars);
                }
                else if (choice == 2)
                {
                    PrintTrucks(trucks);
                }
                else if (choice == 3)
                {
                    PrintMotorcycles(motorcycles);
                }
                else if (choice == 4)
                {
                    PrintCustomers(customers);
                }
                else if (choice == 5)
                {
                    PrintCars(cars);
                    PrintTrucks(trucks);
                    PrintMotorcycles(motorcycles);
                    PrintCustomers(customers);
                }
                else if (choice == 0)
                {
                    Console.WriteLine("Программа завершена.");
                }
                else
                {
                    Console.WriteLine("Ошибка: такого пункта меню нет.");
                }

                Console.WriteLine();

            } while (choice != 0);
        }

        static void PrintCars(Car[] cars)
        {
            Console.WriteLine("========== АВТОМОБИЛИ ==========");
            Console.WriteLine();

            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine($"Автомобиль №{i + 1}");
                cars[i].PrintCarInfo();
            }
        }

        static void PrintTrucks(Truck[] trucks)
        {
            Console.WriteLine("========== ГРУЗОВИКИ ==========");
            Console.WriteLine();

            for (int i = 0; i < trucks.Length; i++)
            {
                Console.WriteLine($"Грузовик №{i + 1}");
                trucks[i].PrintTruckInfo();
            }
        }

        static void PrintMotorcycles(Motorcycle[] motorcycles)
        {
            Console.WriteLine("========== МОТОЦИКЛЫ ==========");
            Console.WriteLine();

            for (int i = 0; i < motorcycles.Length; i++)
            {
                Console.WriteLine($"Мотоцикл {i + 1}");
                motorcycles[i].PrintMotorcycleInfo();
            }
        }

        static void PrintCustomers(Customer[] customers)
        {
            Console.WriteLine("========== ПОКУПАТЕЛИ ==========");
            Console.WriteLine();

            for (int i = 0; i < customers.Length; i++)
            {
                Console.WriteLine($"Покупатель №{i + 1}");
                customers[i].PrintCustomerInfo();
            }
        }

    }







}
    

