using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp2.baseEntity;

namespace WindowsFormsApp2.baseEntity
{
    public class Enemy
    {
        Player player = new Player();
        string Name; int Level;
        int Attack;
        int Defence;
        int Health;
        int MaxHealth;
        int rewardMoney; int rewardXP;

        public Enemy(string Name, int Level, int Attack, int Defence, int Health, int MaxHealth, int rewardMoney, int rewardXP)
        { this.Name = Name;
            this.Name = Name;
            this.Level = Level;
            this.Attack = Attack;
            this.Defence = Defence;
            this.Health = Health;
            this.MaxHealth = MaxHealth;
            this.rewardMoney = rewardMoney;
            this.rewardXP = rewardXP;
        }
    }
}
