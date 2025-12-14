using DungeonRooms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DungeonRooms
{
    public class WorkshopArchive
    {
        public List<Workshop> Workshops { get; set; }

        public WorkshopArchive()
        {
            Workshops = new List<Workshop>();
        }

        public WorkshopArchive(List<Workshop> workshops)
        {
            Workshops = workshops;
        }

        
        public string Serialize()
        {
            var lines = new List<string>();

            foreach (var workshop in Workshops)
            {
                lines.AddRange(workshop.ToText().Split(new[] { Environment.NewLine }, StringSplitOptions.None));
                lines.Add(""); // Пустая строка как разделитель
            }

            return string.Join(Environment.NewLine, lines);
        }

        
        public static WorkshopArchive Deserialize(string text)
        {
            var workshops = new List<Workshop>();
            var lines = text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            int i = 0;
            while (i < lines.Length)
            {
                
                while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i]))
                    i++;

                if (i >= lines.Length)
                    break;

                
                string name = lines[i++];

                if (i >= lines.Length)
                    break;


                string date = lines[i++];

                var workshop = new Workshop(name, date);

                
                while (i < lines.Length && !string.IsNullOrWhiteSpace(lines[i]))
                {
                    workshop.Tools.Add(PowerToolValidator.FromText(lines[i]));
                    i++;
                }

                workshops.Add(workshop);

               
                i++;
            }

            return new WorkshopArchive(workshops);
        }

        public override string ToString()
        {
            var result = $"АРХИВ ЦЕХОВ (всего: {Workshops.Count})\n";
            result += "=".PadRight(50, '=') + "\n";

            foreach (var workshop in Workshops)
            {
                result += workshop.ToString() + "\n";
            }

            return result;
        }
    }
}