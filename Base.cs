using System;
namespace Lab8_SHrap
{
    class Company
    {
        public string Title { get; set; }

        public Company(string title)
        {
            Title = title;
        }

        public void Print()
        {
            Console.WriteLine($"Компания: {Title}");
        }
    }
}
namespace MyApp.Models
{
    class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public void PrintUserInfo()
        {
            Console.WriteLine($"Пользователь: {Name}, Email: {Email}, Активен: {IsActive}");
        }
    }
}



