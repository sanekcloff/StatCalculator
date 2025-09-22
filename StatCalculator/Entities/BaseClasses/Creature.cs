using StatCalculator.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatCalculator.Entities.BaseClasses
{
    public abstract class Creature
    {
        protected Creature(ushort lvl, Health health, Stamina stamina, Food food, Water water, Oxygen oxygen, Weight weight, Damage damage, Speed speed, Torpor torpor)
        {
            Level = new Level(lvl);
            Health = health;
            Stamina = stamina;
            Food = food;
            Water = water;
            Oxygen = oxygen;
            Weight = weight;
            Damage = damage;
            Speed = speed;
            Torpor = torpor;  
            RandomizeCreature();
        }

        // Уровень
        protected readonly Level Level;
        // Здоровье
        protected readonly Health Health;
        // Выносливость
        protected readonly Stamina Stamina;
        // Еда
        protected readonly Food Food;
        // Вода
        protected readonly Water Water;
        // Кислород
        protected readonly Oxygen Oxygen;
        // Вес
        protected readonly Weight Weight;
        // Урон
        protected readonly Damage Damage;
        // Скорость
        protected readonly Speed Speed;
        // Оглушение
        protected readonly Torpor Torpor;

        public ushort PointsToStat => Level.FreePoints;
        public void IncreaseLevel()
        {
            Level.IsMustLvlUp();
        }
        private void RandomizeCreature()
        {
            var random = new Random();
            for (int i = 0; i < Level.WildLevel; i++)
            {
                var statNum = random.Next(9);
                switch(statNum)
                {
                    case 0: Health.AddPointsWild(); break;
                    case 1: Stamina.AddPointsWild(); break;
                    case 2: Food.AddPointsWild(); break;
                    case 3: Water.AddPointsWild(); break;
                    case 4: Oxygen.AddPointsWild(); break;
                    case 5: Weight.AddPointsWild(); break;
                    case 6: Damage.AddPointsWild(); break;
                    case 7: Speed.AddPointsWild(); break;
                    case 8: Torpor.AddPointsWild(); break;
                };
            }
        }
        public override string ToString()
        {
            var str = $"{GetType().Name}\n" +
                $"- Health: {Health}\n" +
                $"- Stamina: {Stamina}\n" +
                $"- Food: {Food}\n" +
                $"- Water: {Water}\n" +
                $"- Oxygen: {Oxygen}\n" +
                $"- Weight: {Weight}\n" +
                $"- Damage: {Damage}\n" +
                $"- Speed: {Speed}\n" +
                $"- Torpor: {Torpor}"; 
            return str;
        }
    }
}
