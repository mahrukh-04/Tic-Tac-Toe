using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public static string Text1;
        public static string Text2;
        public Form2()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string player1 = txt_box1.Text.Trim();
            string player2 = txt_box2.Text.Trim();
            if (string.IsNullOrEmpty(player1) || string.IsNullOrEmpty(player2))
            {
                MessageBox.Show("Please enter names for both players.", "Validation Error");
                return;
            }

            if (!Regex.IsMatch(player1, @"^[a-zA-Z\s]+$") || !Regex.IsMatch(player2, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Names should contain alphabets only (A–Z or a–z).", "Validation Error");
                return;
            }
            Text1 = player1;
            Text2 = player2;
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
            Text1 = txt_box1.Text;
            Text2 = txt_box2.Text;
        }

        private void txt_box1_TextChanged(object sender, EventArgs e)
        {
            Text1 = txt_box1.Text;
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txt_box2_TextChanged(object sender, EventArgs e)
        {
            Text2 = txt_box2.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
