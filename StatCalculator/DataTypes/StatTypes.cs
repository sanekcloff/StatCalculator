using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatCalculator.DataTypes
{
    public abstract class StatBase
    {
        protected StatBase(float @base, float perLevelWild, float perLevelTamed)
        {
            _base = @base;
            _perLevelWild = perLevelWild;
            _perLevelTamed = perLevelTamed;
        }

        protected float _base; // Базовое значение
        protected float _perLevelWild; // Значение за уровень дикого
        protected float _perLevelTamed; // Значение за уровень прирученого
        protected ushort _pointsWild; // Очки в характеристике дикого
        protected ushort _pointsTamed; // Очки в характеристике прирученого

        public virtual float MaxValue => _base + (_perLevelWild * _pointsWild) + (_pointsTamed * _perLevelTamed);
        public const float MinValue = 0.0f;

        public void AddPoints() => _pointsTamed++;
        public void AddPointsWild() => _pointsWild++;

        public override string ToString()
        {
            return $"{MaxValue}% ( {_pointsWild} / {_pointsTamed})";
        }
    }
    public class IncreasingStat : StatBase
    {
        public IncreasingStat(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
            CurrentValue = MaxValue;
        }
        public float CurrentValue { get; protected set; }
        public void IncreaseValue(float value) => CurrentValue += value;
        public void DecreaseValue(float value) => CurrentValue -= value;
        public override string ToString()
        {
            return $"{CurrentValue}/{MaxValue} ( {_pointsWild} / {_pointsTamed})";
        }
    }
    public class Level
    {
        public Level(ushort wildLevel) 
        {
            _wildLevel = wildLevel;
            _baseLevel = 1;
            _currentExp = 0;
        }
        private ushort _wildLevel; // Уровень дикого существа
        private ushort _baseLevel; // Стартовое значение уровня для прирученого
        private ushort _currentLevel; // Текущее значение

        private float _currentExp; // Текущее значение опыта

        private ushort _points; // Очки для распределения
        public ushort FreePoints => _points;
        public ushort WildLevel => _wildLevel;
        public float MaxExp => (float)Math.Pow(_currentLevel * 10, 2);
        public bool IsMustLvlUp()
        {
            if (_currentExp >= MaxExp)
            {
                _points++;
                return true;
            }
            return false;
        }
    }
    public class Health : IncreasingStat
    {
        // базовое значение  - 100
        // значение за уровень (дикий) 10
        // значение за уровень (прирученный) + 1.5%
        public Health(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Stamina : IncreasingStat
    {
        public Stamina(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Food : IncreasingStat
    {
        public Food(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Water : IncreasingStat
    {
        public Water(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Oxygen : IncreasingStat
    {
        public Oxygen(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Weight : IncreasingStat
    {
        public Weight(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
    public class Damage : StatBase
    {
        public Damage(float damage, float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
            _damageBase = damage;
        }
        private float _damageBase;
        public float DamageValue => _damageBase * MaxValue;
    }
    public class Speed : StatBase
    {
        public Speed(float speed, float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
            _speedBase = speed;
        }
        private float _speedBase;
        public float SpeedValue => _speedBase * MaxValue;
    }
    public class Torpor : IncreasingStat
    {
        public Torpor(float @base, float perLevelWild, float perLevelTamed) : base(@base, perLevelWild, perLevelTamed)
        {
        }
    }
}
