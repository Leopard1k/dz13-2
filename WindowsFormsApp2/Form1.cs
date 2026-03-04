using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WindowsFormsApp2.baseEntity;
using static WindowsFormsApp2.baseEntity.Player;

namespace WindowsFormsApp2.baseEntity
{
    public partial class Form1 : Form
    {

        

        public Form1()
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


        //private void button1_Click(object sender, EventArgs e)
        //{

        //}
        //class player
        //{

        //    protected double money = 0;

        //    public player( double Strength, double Endurance, double Agility, double Intelligence, double Health, double Mana, double Money, double Lvl, double Exp )
        //    {


        //    }



        //    public double getMoney() { return money; }
        //}
        //class Weapon : player
        //{
        //    double damage = 10;
        //    double price = 100;

        //    public Weapon(double price, double damage)

        //    {
        //        this.damage = damage;
        //        this.price = price;
        //    }

        //    public void strike()
        //    {
        //        Console.WriteLine("Weapon " + "player" + " strikes for " + damage + " damage!");
        //    }
        //}

        //class armor : player
        //{

        //    double def = 100;
        //    double price = 100;
        //    double damage = 10;
        //               public armor(double price, double def, double Strength, double Endurance, double Agility, double Intelligence, double Health, double Mana, double Money, double Lvl, double Exp)
        //        : base(Strength, Endurance, Agility, Intelligence, Health, Mana, Money, Lvl, Exp)
        //    {
        //        this.def = def;
        //        this.price = price;


        //    }

        //    public void strike()
        //    {
        //        Console.WriteLine("Weapon " + "player" + " strikes for " + (damage / 2) + " damage!");
        //    }
        //}




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();


            int chance = rnd.Next(1, 101);


            if (chance <= 25)
            {
                Form2 secondForm = new Form2();

                // Открываем её
                secondForm.Show();

                // (Опционально) Если нужно закрыть текущую форму:
                // this.Hide(); 
            }
            else if (chance <= 50)
            {
                Form3 thirdForm = new Form3();

                // Открываем её
                thirdForm.Show();

                // (Опционально) Если нужно закрыть текущую форму:
                // this.Hide(); 
            }
            else if (chance <= 75)
            {
                int choice = rnd.Next(1, 5);

                // Визначаємо, що означає кожне число
                switch (choice)
                {
                    case 1:
                        MessageBox.Show("ви знайшли грошщі + 100");
                        Player player = new Player();
                        player.Money += 100; // Додаємо гроші гравцю
                        break; // <-- Add break to prevent fall-through
                    case 2:
                        MessageBox.Show("ви знайшли зілля регенерації + додаткових 20hp");
                        Player.player playerStats = new Player.player();
                        playerStats.Health += 20; 
                        break;
                    case 3:
                        MessageBox.Show("ви знайшли зілля сили +5 до сили");
                        Player.player playerStats2 = new Player.player();
                        playerStats2.Strength += 5;
                        break;
                    case 4:
                        MessageBox.Show("ви загубили 20 монет");
                        Player.player playerStats3 = new Player.player();
                        playerStats3.Money -= 20;
                        break;
                    case 5:
                        MessageBox.Show("ви впали і підвернули ногу -20hp");
                        Player.player playerStats4 = new Player.player();
                        playerStats4.Health += 20;
                        
                        break;
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
    
    



}

