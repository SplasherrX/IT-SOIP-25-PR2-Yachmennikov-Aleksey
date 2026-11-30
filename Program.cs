using System.Dynamic;
using System.Reflection;

namespace ConsoleAppFinal10_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle[] vehicles =
            {
            new Car("Porshe", "panamera_GT", 2011, 4),
            new Car("Denza", "z9_GT", 2025, 4),
            new Car("BMW", "m5", 1985, 4),
            new Motorcycle("Урал", "gear up", 2021, true),
            new Motorcycle("Honda", "cb400 super four", 2015, false),
            new Motorcycle("BMW", "r 1250 gs", 2022, false)
            };

            foreach (var vehicle in vehicles)
            {
                Console.WriteLine($"\n{vehicle.GetInfo()}");
                vehicle.StartEngine();
            }
            IDrivable[] drivables =
            {
            new Car("Porshe", "panamera_GT", 2011, 4),
            new Motorcycle("BMW", "r 1250 gs", 2022, false)
            };

            foreach (var item in drivables)
            {
                item.Drive();
            }
        }
    }
    public abstract class Vehicle
    {
        protected string? brand;
        protected string? model;
        protected int year;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        protected Vehicle(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
        }

        public abstract void StartEngine();
        public virtual string GetInfo()
        {
            return $"Информация о транспортном средстве: \nБренд (Марка): {Brand},\nМодель: {Model},\nГод выпуска: {Year}.";
        }
    }
    public class Car : Vehicle, IDrivable
    {
        protected int numberOfDoors;
        public int NumberOfDoors
        {
            get { return numberOfDoors; }
            set { numberOfDoors = value; }
        }

        public Car(string brand, string model, int year, int numberOfDoors) : base(brand, model, year)
        {
            NumberOfDoors = numberOfDoors;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"\nДвигатель автомобиля делает брр-бррр!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nКоличество дверей: {numberOfDoors}";
        }
        public void Drive()
        {
            Console.WriteLine("Автомобиль едет по дороге.");
        }
    }
    public class Motorcycle : Vehicle, IDrivable
    {
        protected bool hasSidecar;
        public bool HasSidecar
        {
            get { return hasSidecar; }
            set { hasSidecar = value; }
        }

        public Motorcycle(string brand, string model, int year, bool hasSidecar) : base(brand, model, year)
        {
            HasSidecar = hasSidecar;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"\nДвигатель ревёт!");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nНаличие коляски: {hasSidecar}";
        }
        public void Drive()
        {
            Console.WriteLine("Мотэк едет по дороге.");
        }
    }
    public interface IDrivable
    {
        void Drive();
    }
}


