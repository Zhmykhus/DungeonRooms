using System;

namespace DungeonRooms
{
    public static class PowerToolValidator
    {
        public static PowerTool DeserializeWithValidation(string text)
        {
            var parts = text.Split('|');

            if (parts.Length != 5)
                throw new FormatException($"Некорректный формат строки: {text}");

            
            if (string.IsNullOrWhiteSpace(parts[0]) ||
                string.IsNullOrWhiteSpace(parts[1]) ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                string.IsNullOrWhiteSpace(parts[3]) ||
                string.IsNullOrWhiteSpace(parts[4]))
            {
                throw new ArgumentException("Все поля должны быть не пустыми");
            }

            int id = int.Parse(parts[0]);
            string name = parts[1];
            string type = parts[2];
            int power = int.Parse(parts[3]);
            decimal price = decimal.Parse(parts[4]);

           
            if (id <= 0)
                throw new ArgumentException($"ID должен быть положительным числом: {id}");
            

            if (power < 0)
                throw new ArgumentException($"Мощность не может быть меньше 0: {power}");

            
            if (price < 1000 || price > 100000)
                throw new ArgumentException($"Цена должна быть в диапазоне 1000-100000: {price}");

            return new PowerTool(id, name, type, power, price);
        }

        public static PowerTool FromText(string text)
        {
            var parts = text.Split('|');

            if (parts.Length != 5)
                throw new FormatException($"Некорректный формат строки: {text}");

            return new PowerTool
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Type = parts[2],
                Power = int.Parse(parts[3]),
                Price = decimal.Parse(parts[4])
            };
        }
    }
}

