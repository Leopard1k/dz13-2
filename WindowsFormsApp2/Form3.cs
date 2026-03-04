using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.baseEntity;

namespace WindowsFormsApp2
{
    //Player player = new Player(); //мені гпт сказав його вставить щоб підєднать клас Player до форми 
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            Player.player playerStats = new Player.player(); // Create an instance of the nested player class
            Player player = new Player(); // Create an instance of the Player class
            label7.Text = "Money: " + player.Money;
            label3.Text = "Strength: " + playerStats.Strength; // Use playerStats for Strength
            label2.Text = "Endurance: " + playerStats.Endurance;
            label6.Text = "Agility: " + playerStats.Agility;
            label1.Text = "Intelligence: " + playerStats.Intelligence;
            label5.Text = "Health: " + playerStats.Health;
            label4.Text = "Mana: " + playerStats.Mana;
            label8.Text = "Lvl: " + playerStats.Lvl;
            label9.Text = "Exp: " + playerStats.Exp;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}
