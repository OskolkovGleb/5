using System;
using System.Collections.Generic;

namespace PrototypePattern
{
    public interface IMyCloneable<T> where T : class
    {
        T MyClone();
    }

    public abstract class Vehicle : IMyCloneable<Vehicle>, ICloneable
    {
        public string Manufacturer { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }

        protected Vehicle(string manufacturer, int year, decimal price)
        {
            Manufacturer = manufacturer;
            Year = year;
            Price = price;
        }

        protected Vehicle(Vehicle source)
        {
            Manufacturer = source.Manufacturer;
            Year = source.Year;
            Price = source.Price;
        }

        public abstract Vehicle MyClone();
        public abstract object Clone();
    }

    public class Car : Vehicle, IMyCloneable<Car>, ICloneable
    {
        public int Doors { get; set; }
        public string EngineType { get; set; }

        public Car(string manufacturer, int year, decimal price, int doors, string engineType)
            : base(manufacturer, year, price)
        {
            Doors = doors;
            EngineType = engineType;
        }

        protected Car(Car source) : base(source)
        {
            Doors = source.Doors;
            EngineType = source.EngineType;
        }

        public override Vehicle MyClone() => new Car(this);
        public override object Clone() => MyClone();

        Car IMyCloneable<Car>.MyClone() => new Car(this);
    }

    public class Truck : Vehicle, IMyCloneable<Truck>, ICloneable
    {
        public double LoadCapacity { get; set; }
        public bool HasTrailer { get; set; }

        public Truck(string manufacturer, int year, decimal price, double loadCapacity, bool hasTrailer)
            : base(manufacturer, year, price)
        {
            LoadCapacity = loadCapacity;
            HasTrailer = hasTrailer;
        }

        protected Truck(Truck source) : base(source)
        {
            LoadCapacity = source.LoadCapacity;
            HasTrailer = source.HasTrailer;
        }

        public override Vehicle MyClone() => new Truck(this);
        public override object Clone() => MyClone();

        Truck IMyCloneable<Truck>.MyClone() => new Truck(this);
    }

    public class ElectricCar : Car, IMyCloneable<ElectricCar>, ICloneable
    {
        public int BatteryCapacity { get; set; }
        public int Range { get; set; }

        public ElectricCar(string manufacturer, int year, decimal price, int doors, string engineType,
                          int batteryCapacity, int range)
            : base(manufacturer, year, price, doors, engineType)
        {
            BatteryCapacity = batteryCapacity;
            Range = range;
        }

        protected ElectricCar(ElectricCar source) : base(source)
        {
            BatteryCapacity = source.BatteryCapacity;
            Range = source.Range;
        }

        public override Vehicle MyClone() => new ElectricCar(this);
        public override object Clone() => MyClone();

        ElectricCar IMyCloneable<ElectricCar>.MyClone() => new ElectricCar(this);
    }

    public class LuxuryCar : Car, IMyCloneable<LuxuryCar>, ICloneable
    {
        public bool HasMassageSeats { get; set; }
        public List<string> AdditionalFeatures { get; set; }

        public LuxuryCar(string manufacturer, int year, decimal price, int doors, string engineType,
                        bool hasMassageSeats, List<string> additionalFeatures)
            : base(manufacturer, year, price, doors, engineType)
        {
            HasMassageSeats = hasMassageSeats;
            AdditionalFeatures = new List<string>(additionalFeatures);
        }

        protected LuxuryCar(LuxuryCar source) : base(source)
        {
            HasMassageSeats = source.HasMassageSeats;
            AdditionalFeatures = new List<string>(source.AdditionalFeatures);
        }

        public override Vehicle MyClone() => new LuxuryCar(this);
        public override object Clone() => MyClone();

        LuxuryCar IMyCloneable<LuxuryCar>.MyClone() => new LuxuryCar(this);
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Тестирование паттерна Прототип ===\n");

            var originalCar = new Car("Toyota", 2022, 25000m, 4, "V6");
            var clonedCar = (originalCar as IMyCloneable<Car>).MyClone();
            Console.WriteLine($"Оригинал Car: {originalCar.Manufacturer} {originalCar.Year}, {originalCar.Doors} дверей");
            Console.WriteLine($"Клон Car: {clonedCar.Manufacturer} {clonedCar.Year}, {clonedCar.Doors} дверей");
            Console.WriteLine($"Равны ли объекты: {ReferenceEquals(originalCar, clonedCar)}");
            Console.WriteLine($"Идентичны ли данные: {originalCar.Manufacturer == clonedCar.Manufacturer && originalCar.Doors == clonedCar.Doors}\n");

            var originalTruck = new Truck("Volvo", 2023, 75000m, 15.5, true);
            var clonedTruck = (originalTruck as IMyCloneable<Truck>).MyClone();
            Console.WriteLine($"Оригинал Truck: {originalTruck.Manufacturer}, грузоподъемность {originalTruck.LoadCapacity}т");
            Console.WriteLine($"Клон Truck: {clonedTruck.Manufacturer}, грузоподъемность {clonedTruck.LoadCapacity}т");
            clonedTruck.LoadCapacity = 20.0;
            Console.WriteLine($"Изменена грузоподъемность клона на {clonedTruck.LoadCapacity}т");
            Console.WriteLine($"Грузоподъемность оригинала: {originalTruck.LoadCapacity}т\n");

            var originalElectric = new ElectricCar("Tesla", 2024, 55000m, 4, "Electric", 100, 500);
            var clonedElectric = (originalElectric as IMyCloneable<ElectricCar>).MyClone();
            Console.WriteLine($"Оригинал ElectricCar: {originalElectric.Manufacturer}, запас хода {originalElectric.Range}км");
            Console.WriteLine($"Клон ElectricCar: {clonedElectric.Manufacturer}, запас хода {clonedElectric.Range}км");

            var vehicleClone = originalElectric.MyClone();
            Console.WriteLine($"Клон через базовый метод: {vehicleClone.GetType().Name} - {vehicleClone.Manufacturer}\n");

            var features = new List<string> { "Панорамная крыша", "Кожаный салон", "Обогрев сидений" };
            var originalLuxury = new LuxuryCar("Mercedes", 2024, 120000m, 4, "V8", true, features);
            var clonedLuxury = (originalLuxury as IMyCloneable<LuxuryCar>).MyClone();

            Console.WriteLine($"Оригинал LuxuryCar: {originalLuxury.Manufacturer}, массаж сидений: {originalLuxury.HasMassageSeats}");
            Console.WriteLine($"Клон LuxuryCar: {clonedLuxury.Manufacturer}, массаж сидений: {clonedLuxury.HasMassageSeats}");

            clonedLuxury.AdditionalFeatures.Add("Новая функция");
            Console.WriteLine($"Доп. функции оригинала: {string.Join(", ", originalLuxury.AdditionalFeatures)}");
            Console.WriteLine($"Доп. функции клона: {string.Join(", ", clonedLuxury.AdditionalFeatures)}\n");

            Console.WriteLine("=== Тестирование ICloneable ===");
            var cloneableCar = new Car("BMW", 2023, 45000m, 2, "V8");
            var clonedViaICloneable = (Car)cloneableCar.Clone();
            Console.WriteLine($"Через ICloneable: {clonedViaICloneable.Manufacturer} {clonedViaICloneable.Year}\n");

            Console.WriteLine("=== Сравнение интерфейсов ===");
            Console.WriteLine("Преимущества IMyCloneable<T>:");
            Console.WriteLine("1. Типобезопасность - возвращает конкретный тип");
            Console.WriteLine("2. Нет необходимости в приведении типов");
            Console.WriteLine("3. Поддержка дженериков для лучшей читаемости");
            Console.WriteLine("\nНедостатки IMyCloneable<T>:");
            Console.WriteLine("1. Нестандартный интерфейс, нужно реализовывать самостоятельно");
            Console.WriteLine("2. Нет поддержки в стандартных библиотеках");
            Console.WriteLine("\nПреимущества ICloneable:");
            Console.WriteLine("1. Стандартный интерфейс .NET");
            Console.WriteLine("2. Поддерживается многими библиотеками и фреймворками");
            Console.WriteLine("\nНедостатки ICloneable:");
            Console.WriteLine("1. Отсутствие типобезопасности - возвращает object");
            Console.WriteLine("2. Неясно, поверхностное или глубокое копирование");
            Console.WriteLine("3. Требуется приведение типов при использовании");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}