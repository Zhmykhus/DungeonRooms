using DungeonRooms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DungeonRooms
{
    public class Workshop
    {
        public string Name { get; set; }
        public List<PowerTool> Tools { get; set; }
        public string LastInventoryDate { get; set; }

        public Workshop()
        {
            Tools = new List<PowerTool>();
        }

        public Workshop(string name, string lastInventoryDate)
        {
            Name = name;
            LastInventoryDate = lastInventoryDate;
            Tools = new List<PowerTool>();
        }
        
        public string ToText()
        {
            var lines = new List<string>();
            lines.Add(Name);
            lines.Add(LastInventoryDate);
            lines.AddRange(Tools.Select(tool => tool.ToText()));
            return string.Join(Environment.NewLine, lines);
        }

        
        public static Workshop FromText(string text)
        {
            var lines = text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            if (lines.Length < 2)
                throw new FormatException("Некорректный формат данных цеха");

            var workshop = new Workshop
            {
                Name = lines[0],
                LastInventoryDate = lines[1]
            };

            for (int i = 2; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    workshop.Tools.Add(PowerToolValidator.FromText(lines[i]));
                }
            }

            return workshop;
        }


        public override string ToString()
        {
            var result = $"Цех: {Name}\nДата последней инвентаризации: {LastInventoryDate}\nИнструменты:\n";
            foreach (var tool in Tools)
            {
                result += $"  {tool}\n";
            }
            return result;
        }
    }
}