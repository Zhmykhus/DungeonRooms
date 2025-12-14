using System;

namespace DungeonRooms
{
    public class PowerTool
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Power { get; set; }
        public decimal Price { get; set; }

        public PowerTool() { }

        public PowerTool(int id, string name, string type, int power, decimal price)
        {
            Id = id;
            Name = name;
            Type = type;
            Power = power;
            Price = price;
        }

        
        public string ToText()
        {
            return $"{Id}|{Name}|{Type}|{Power}|{Price}";
        }


        
        public override string ToString()
        {
            return $"{Id}. {Name} ({Type}), мощность: {Power}Вт, цена: {Price}руб.";
        }
    }
}