using System;

namespace MyApp.Models
{
    public class ValueChecker
    {
        public void CheckType(object input)
        {
            if (input == null)
            {
                Console.WriteLine("Null - ссылочный тип");
                return;
            }

            Type type = input.GetType();

            if (type.IsValueType)
            {
                Console.WriteLine($"Значимый тип ({type.Name})");
            }
            else
            {
                Console.WriteLine($"Ссылочный тип ({type.Name})");
            }
        }
    }
}