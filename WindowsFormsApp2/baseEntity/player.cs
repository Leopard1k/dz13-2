using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2.baseEntity
{
    public class Player
    {
        public double Money = 100;

        public class player
        {
            public double Strength { get; set; } = 10;
            public double Endurance { get; set; } = 100;
            public double Agility { get; set; } = 10;
            public double Intelligence { get; set; } = 100;
            public double Health { get; set; } = 100;
            public double Mana { get; set; } = 50;
            public double Money { get; set; } = 100;
            public double Lvl { get; set; } = 1;
            public double Exp { get; set; } = 0;
        }
        //public Player(double strength, double endurance, double agility,
        //              double intelligence, double health, double mana,
        //              double money, double lvl, double exp)
        //{
           
        //}

        public double GetMoney()
        {
            return Money;
        }
    }
}
