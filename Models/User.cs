public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public void PrintUserInfo()
        {
            Console.WriteLine($"Пользователь: {Name}, Email: {Email}, Активен: {IsActive}");
        }
    }
