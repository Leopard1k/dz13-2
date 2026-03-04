using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.baseEntity;

namespace WindowsFormsApp2.game
{
    internal class weapomGenerator
    {
        private Random rand = new Random();
        private readonly string[] weaponNames =
        {
        "Булава",
        "Платиновий меч",
        "Сокира лісника",
        "Мачете",
        "Магічні Шурикени",
        "Проклятий посох"
        };

            public weapon GenerateWeapon()
            {
                int index = rand.Next(0, weaponNames.Length);
                string name = weaponNames[index];

                int attack = rand.Next(5, 51);
                int price = attack * 10;
            
                return new weapon(name, price, attack);
            }

            public List<weapon> generateWeapons(int count)
            {
                List<weapon> weapons = new List<weapon>();
            
                for (int i = 0; i < count; i++)
                {
                    weapons.Add(GenerateWeapon());
                }
                return weapons;
            }
    }
} 
