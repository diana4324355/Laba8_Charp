namespace MyApp.Models
{
    public class Car
    {
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public int Mileage { get; set; }

        public void PrintInfo()
        {
            System.Console.WriteLine($"Автомобиль: {Brand} {Model}, Год: {Year}, Пробег: {Mileage} км");
        }
    }
}