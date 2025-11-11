using System;
using MyApp.Models;


class Program
{
    static void Main(string[] args)
    {
        // Задание 1
        //Car car1 = new Car
        //{
        //    Brand = "Toyota",
        //    Model = "Camry",
        //    Year = 2020,
        //    Mileage = 50000
        //};
        //Car car2 = new Car
        //{
        //    Brand = "Honda",
        //    Model = "Civic",
        //    Year = 2018,
        //    Mileage = 75000
        //};
        //car1.PrintInfo();
        //car2.PrintInfo();

        //Задание 2
        //User user = new User
        //{
        //    Name = "Иван",
        //    Email = "ivan@mail.ru",
        //    IsActive = true
        //};
        //user.PrintUserInfo();

        //Задание 3
        //ValueChecker checker = new ValueChecker();

        //Console.Write("checkType(5): ");
        //checker.CheckType(5);

        //Console.Write("checkType(\"Hello\"): ");
        //checker.CheckType("Hello");

        //Console.Write("checkType(3.14): ");
        //checker.CheckType(3.14);

        //Console.Write("checkType(true): ");
        //checker.CheckType(true);

        //Console.Write("checkType(new Car()): ");
        //checker.CheckType(new Car());

        //Задание 4
        //CustomNamespace.System customSystem = new CustomNamespace.System();
        //customSystem.PrintVersion();

        //Console.WriteLine("\nДемонстрация конфликта имен:");
        //Console.WriteLine("// System.Console.WriteLine(\"Тест\"); - ОШИБКА КОМПИЛЯЦИИ!");

        //Console.WriteLine("\nРешение конфликта с помощью global::");
        //global::System.Console.WriteLine("Эта строка выведена с помощью global::System.Console.WriteLine");

        //Задание 5
        Rectangle rect = new Rectangle
        {
            Width = 20,
            Height = 15,
            Position = new Point(10, 10)
        };

        Console.WriteLine($"Прямоугольник: позиция ({rect.Position.X},{rect.Position.Y}), ширина {rect.Width}, высота {rect.Height}");
        Console.WriteLine($"Площадь: {rect.CalculateArea()}");
        Console.WriteLine($"Периметр: {rect.CalculatePerimeter()}");

        Point testPoint1 = new Point(15, 15);
        Point testPoint2 = new Point(5, 5);
        Point testPoint3 = new Point(25, 20);

        Console.WriteLine($"Точка ({testPoint1.X},{testPoint1.Y}) внутри прямоугольника: {rect.ContainsPoint(testPoint1)}");
        Console.WriteLine($"Точка ({testPoint2.X},{testPoint2.Y}) внутри прямоугольника: {rect.ContainsPoint(testPoint2)}");
        Console.WriteLine($"Точка ({testPoint3.X},{testPoint3.Y}) внутри прямоугольника: {rect.ContainsPoint(testPoint3)}");
    }
}
