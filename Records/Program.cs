using System;
using System.Text;

namespace Records
{
    public record Car(string Manufacturer, string Model, int Year)
    {
        public virtual void PrintInfo()
        {
            Console.WriteLine("{0} {1} ({2})", Manufacturer, Model, Year);
        }
    }

    public record ElectricCar(string Manufacturer, string Model, int Year, int BatteryCapacity)
        : Car(Manufacturer, Model, Year)
    {
        public override void PrintInfo()
        {
            Console.WriteLine(
                "{0} {1} ({2}). Battery capacity: {3} kWh",
                Manufacturer,
                Model,
                Year,
                BatteryCapacity
            );
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Car[] cars =
            {
                new Car("Toyota", "RAV4", 2026),
                new Car("BMW", "X5", 2024),
                new Car("Audi", "A6", 2025),

                new ElectricCar("Tesla", "Model S", 2025, 100),
                new ElectricCar("Nissan", "Leaf", 2023, 62),
                new ElectricCar("Hyundai", "Ioniq 5", 2024, 77)
            };

            Console.WriteLine("Усі автомобілі");
            foreach (Car car in cars)
            {
                car.PrintInfo();
            }

            var electricCars = cars.OfType<ElectricCar>();

            Console.WriteLine("\nЕлектромобілі");
            foreach (var eCar in electricCars)
            {
                eCar.PrintInfo();
            }

            var newestCar = cars.OrderByDescending(c => c.Year).First();

            Console.WriteLine("\nНайновіший автомобіль");
            newestCar.PrintInfo();

            var bestBatteryCar = cars
                .OfType<ElectricCar>()
                .OrderByDescending(e => e.BatteryCapacity)
                .First();

            Console.WriteLine("\nЕлектромобіль з найбільшою батареєю");
            bestBatteryCar.PrintInfo();
        }
    }
}