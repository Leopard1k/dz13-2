using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2.baseEntity
{
    internal class weapon
    {
        double damage = 10;
        double price = 100;
        public weapon(string name, double price, double damage)
        {
            this.damage = damage;
        }
        public void strike()
        {
            Console.WriteLine("Weapon " + "player" + " strikes for " + damage + " damage!");
        }

    }
}   

