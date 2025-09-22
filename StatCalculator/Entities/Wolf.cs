using StatCalculator.DataTypes;
using StatCalculator.Entities.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatCalculator.Entities
{
    public class Wolf : Creature
    {
        public Wolf(ushort lvl) : base(lvl, new Health(100, 15,1.5f), new Stamina(500,120,2.5f), new Food(1000, 400, 5.5f), new Water(100,10,10), new Oxygen(100,20,30), new Weight(600, 25,10), new Damage(240,120,32,5), new Speed(100,100,15,20), new Torpor(1000,100,0))
        {
        }
    }
}
