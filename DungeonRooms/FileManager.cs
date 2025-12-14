using DungeonRooms;
using System;
using System.IO;

namespace TextArchiveOfBlueprints
{
    public static class FileManager
    {
        
        public static void SaveWorkshopToFile(Workshop workshop, string filename)
        {
            File.WriteAllText(filename, workshop.ToText());
            Console.WriteLine($"Данные цеха '{workshop.Name}' сохранены в файл: {filename}");
        }

       
        public static Workshop LoadWorkshopFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Файл не найден: {filename}");
                return null;
            }

            try
            {
                var text = File.ReadAllText(filename);
                return Workshop.FromText(text);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке файла {filename}: {ex.Message}");
                return null;
            }
        }

        
        public static void SaveArchiveToFile(WorkshopArchive archive, string filename)
        {
            File.WriteAllText(filename, archive.Serialize());
            Console.WriteLine($"Архив сохранен в файл: {filename} (содержит {archive.Workshops.Count} цехов)");
        }

        
        public static WorkshopArchive LoadArchiveFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Архивный файл не найден: {filename}");
                return new WorkshopArchive();
            }

            try
            {
                var text = File.ReadAllText(filename);
                return WorkshopArchive.Deserialize(text);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке архива {filename}: {ex.Message}");
                return new WorkshopArchive();
            }
        }
    }
}