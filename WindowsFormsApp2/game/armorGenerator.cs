using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.baseEntity;

namespace WindowsFormsApp2.game
{
    internal class armorGenerator
    {
        private Random rand = new Random();
        private readonly string[] armorNames =
        {
        "шкіряна броня",
        "залізні обладунки",
        "кольчуга",
        "бронежилет",
        
        };


            public weapon GenerateArmor()
            {
                int index = rand.Next(0, armorNames.Length);
                string name = armorNames[index];

                int attack = rand.Next(5, 51);
                int price = attack * 10;

                return new weapon(name, price, attack);
            }

            //public List<armor> generateArmors(int count)
            //{
            //    List<weapon> armors = new List<weapon>();

            //    for (int i = 0; i < count; i++)
            //    {
            //        armors.Add(GenerateArmor());
            //    }
            //    return armors;
            //}
    }
}
