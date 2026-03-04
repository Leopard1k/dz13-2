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
    
    public partial class Form3 : Form
    {
        
        public double EnemyAtack = 8;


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


            Enemy enemyStats = new Enemy();
            label18.Text = "Strength: " + enemyStats.EStrength;
            label15.Text = "Agility: " + enemyStats.EAgility;
            label16.Text = "Helth: " + enemyStats.EHealth;
            label14.Text = "Money reward: " + enemyStats.EMoneyR;
            label12.Text = " reward: " + enemyStats.EMoneyR;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }




        public double damage = 5;
        public double ULTdamage = 15;


        private void button1_Click(object sender, EventArgs e)
        {
            Enemy enemyStats = new Enemy();
            enemyStats.EHealth -= damage;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button2.Text = "Зачекайте...";

            Enemy enemyStats = new Enemy();
            enemyStats.EHealth -= ULTdamage;

            await Task.Delay(10);

            
            button1.Enabled = true;
            button1.Text = "Натисни мене";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Player.player playerStats = new Player.player();
            playerStats.Health += 15;
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            int originalAtack = (int)EnemyAtack;
            EnemyAtack = (int)(EnemyAtack * 0.5); 

            await Task.Delay(2000);

            EnemyAtack = originalAtack; 

        }

        System.Windows.Forms.Timer autoTimer = new System.Windows.Forms.Timer();

        private void Form3_Load(object sender, EventArgs e)
        {
            
            autoTimer.Interval = 2000; 
            autoTimer.Tick += AutoTimer_Tick; 
            autoTimer.Start(); 
        }

        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            
            Player.player playerStats = new Player.player();
            playerStats.Health -= EnemyAtack;

            
            label5.Text = "Health: " + playerStats.Health;

            Enemy enemyStats = new Enemy();
            if (playerStats.Health <= 0)
            {
                autoTimer.Stop();
                MessageBox.Show("ви програли");
                playerStats.Health =100;
                enemyStats.EHealth = 100;
                this.Hide();
            }
          
            if (enemyStats.EHealth <= 0)
            {
                autoTimer.Stop();
                MessageBox.Show("ви вигралт");
                enemyStats.EHealth = 100;
                playerStats.Health =100;
                    playerStats.Money += enemyStats.EMoneyR;
                    playerStats.Exp += enemyStats.EExpR;
            }
        }
    }
}
