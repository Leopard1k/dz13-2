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

namespace WindowsFormsApp2.baseEntity
{
    public partial class Form2 : Form
    {
        public Form2()  
        {
            InitializeComponent();
            Player player = new Player();
            moneylabel.Text = "Money: " + player.Money;
            label3.Text = "Шкіряна броня: 20 ";
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form3 enemyatackpower = new Form3();
            enemyatackpower.EnemyAtack = 8;
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form3 enemyatackpower = new Form3();
            enemyatackpower.EnemyAtack -= enemyatackpower.EnemyAtack * 0.2;
        }

        private void money_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form3 enemyatackpower = new Form3();
            enemyatackpower.EnemyAtack -= enemyatackpower.EnemyAtack * 0.4;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form3 enemyatackpower = new Form3();
            enemyatackpower.EnemyAtack -= enemyatackpower.EnemyAtack * 0.6;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form3 enemyatackpower = new Form3();
            enemyatackpower.EnemyAtack -= enemyatackpower.EnemyAtack * 0.8;
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Form3 playerdamage = new Form3();
            playerdamage.damage = playerdamage.damage*1.3;

            playerdamage.ULTdamage = playerdamage.damage * 1.3;

        }

        private void label7_Click(object sender, EventArgs e)
        {
            Form3 playerdamage = new Form3();
            playerdamage.damage = playerdamage.damage * 1.5;
            playerdamage.ULTdamage = playerdamage.damage * 1.5;
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Form3 playerdamage = new Form3();
            playerdamage.damage = playerdamage.damage * 1.8;
            playerdamage.ULTdamage = playerdamage.damage * 1.8;
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            Form3 playerdamage = new Form3();
            playerdamage.damage = playerdamage.damage * 2;
            playerdamage.ULTdamage = playerdamage.damage * 1.8;
        }
    }
}
