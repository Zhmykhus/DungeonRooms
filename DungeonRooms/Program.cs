using DungeonRooms;
using System;
using System.Collections.Generic;

namespace TextArchiveOfBlueprints
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕКСТОВЫЙ АРХИВ ЧЕРТЕЖЕЙ ===\n");


            Console.WriteLine("=== КОМНАТА 1: БАЗОВАЯ ТЕКСТОВАЯ СЕРИАЛИЗАЦИЯ ===");

            var tool1 = new PowerTool(1, "Болгарка", "УШМ", 2200, 15000);
            var tool2 = new PowerTool(2, "Дрель", "Электродрель", 800, 4500);
            var tool3 = new PowerTool(3, "Перфоратор", "Ударная дрель", 1200, 12000);

            Console.WriteLine($"Инструмент 1: \"{tool1.ToText()}\"");
            Console.WriteLine($"Инструмент 2: \"{tool2.ToText()}\"");
            Console.WriteLine($"Инструмент 3: \"{tool3.ToText()}\"\n");


            Console.WriteLine("=== КОМНАТА 2: ДЕСЕРИАЛИЗАЦИЯ И ВАЛИДАЦИЯ ===");


            string tool1Text = "1|Болгарка|УШМ|2200|15000";
            string tool2Text = "2|Дрель|Электродрель|800|4500";
            string tool3Text = "3|Перфоратор|Ударная дрель|1200|12000";

            Console.WriteLine("Десериализация с валидацией:");

            try
            {

                var restoredTool1 = PowerToolValidator.DeserializeWithValidation(tool1Text);
                var restoredTool2 = PowerToolValidator.DeserializeWithValidation(tool2Text);
                var restoredTool3 = PowerToolValidator.DeserializeWithValidation(tool3Text);

                Console.WriteLine($"Восстановленный инструмент 1: {restoredTool1}");
                Console.WriteLine($"Восстановленный инструмент 2: {restoredTool2}");
                Console.WriteLine($"Восстановленный инструмент 3: {restoredTool3}");

                Console.WriteLine("\nТесты валидации:");


                try
                {
                    var invalidIdText = "0|Болгарка|УШМ|2200|15000";
                    var invalidTool = PowerToolValidator.DeserializeWithValidation(invalidIdText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"1. ID должен быть положительным: {ex.Message}");
                }


                try
                {
                    var invalidPowerText = "4|Дрель|Электродрель|-100|4500";
                    var invalidTool = PowerToolValidator.DeserializeWithValidation(invalidPowerText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"2. Мощность не может быть меньше 0: {ex.Message}");
                }


                try
                {
                    var invalidPriceText = "5|Инструмент|Тип|1000|500";
                    var invalidTool = PowerToolValidator.DeserializeWithValidation(invalidPriceText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"3. Цена вне диапазона 1000-100000: {ex.Message}");
                }


                try
                {
                    var emptyFieldsText = "|||100|500";
                    var invalidTool = PowerToolValidator.DeserializeWithValidation(emptyFieldsText);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"4. Все поля должны быть заполнены: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();


            Console.WriteLine("=== КОМНАТА 3: КОЛЛЕКЦИИ И СЕРИАЛИЗАЦИЯ ===");


            var workshop1 = new Workshop("Слесарный цех №1", "2024-01-15");
            workshop1.Tools.Add(new PowerTool(1, "Болгарка", "УШМ", 2200, 15000));
            workshop1.Tools.Add(new PowerTool(2, "Торцовочная пила", "Пила", 1800, 22000));
            workshop1.Tools.Add(new PowerTool(3, "Шуруповерт", "Аккумуляторный", 500, 8500));


            var workshop2 = new Workshop("Сборочный цех №2", "2024-01-10");
            workshop2.Tools.Add(new PowerTool(4, "Дрель", "Электродрель", 800, 4500));
            workshop2.Tools.Add(new PowerTool(5, "Перфоратор", "Ударная дрель", 1200, 12000));
            workshop2.Tools.Add(new PowerTool(6, "Шлифовальная машина", "Ленточная", 1100, 9500));
            workshop2.Tools.Add(new PowerTool(7, "Фрезер", "Ручной фрезер", 1400, 18000));

            Console.WriteLine("Цех 1:");
            Console.WriteLine(workshop1);

            Console.WriteLine("Цех 2:");
            Console.WriteLine(workshop2);

            var workshop1Text = workshop1.ToText();
            var workshop2Text = workshop2.ToText();

            Console.WriteLine("\nСериализованный цех 1:");
            Console.WriteLine(workshop1Text);

            Console.WriteLine("\nСериализованный цех 2:");
            Console.WriteLine(workshop2Text);

            var restoredWorkshop1 = Workshop.FromText(workshop1Text);
            Console.WriteLine("\nДесериализованный цех 1 из текста:");
            Console.WriteLine(restoredWorkshop1);

            var restoredWorkshop2 = Workshop.FromText(workshop2Text);
            Console.WriteLine("\nДесериализованный цех 2 из текста:");

            Console.WriteLine(restoredWorkshop1);
            Console.WriteLine(restoredWorkshop2);


            Console.WriteLine("=== КОМНАТА 4: РАБОТА С ФАЙЛАМИ ===");


            FileManager.SaveWorkshopToFile(workshop1, "workshop1.txt");
            FileManager.SaveWorkshopToFile(workshop2, "workshop2.txt");

            var loadedWorkshop1 = FileManager.LoadWorkshopFromFile("workshop1.txt");
            var loadedWorkshop2 = FileManager.LoadWorkshopFromFile("workshop2.txt");

            Console.WriteLine("\nЗагруженный цех 1 из файла:");
            Console.WriteLine(loadedWorkshop1);
            Console.WriteLine("\nЗагруженный цех 2 из файла:");
            Console.WriteLine(loadedWorkshop2);


            Console.WriteLine("Проверка целостности данных:");

            Console.WriteLine($"Цех 1: название сохранено правильно - {workshop1.Name == loadedWorkshop1.Name}");
            Console.WriteLine($"Цех 1: количество инструментов - {workshop1.Tools.Count == loadedWorkshop1.Tools.Count}");
            Console.WriteLine($"Цех 2: название сохранено правильно - {workshop2.Name == loadedWorkshop2.Name}");
            Console.WriteLine($"Цех 2: количество инструментов - {workshop2.Tools.Count == loadedWorkshop2.Tools.Count}");


            var archive = new WorkshopArchive(new List<Workshop> { workshop1, workshop2 });


            FileManager.SaveArchiveToFile(archive, "workshop_archive.txt");


            var loadedArchive = FileManager.LoadArchiveFromFile("workshop_archive.txt");

            Console.WriteLine($"\nЗагружено цехов из архива: {loadedArchive.Workshops.Count}");
            Console.WriteLine(loadedArchive);

            Console.WriteLine("\n=== МИССИЯ ВЫПОЛНЕНА! ЧЕРТЕЖИ ВОССТАНОВЛЕНЫ! ===");
        }
    }
}