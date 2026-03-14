using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        bool started = false;
        private void button1_Click(object sender, EventArgs e)
        {
            if (!started)
            {
                timer1.Start();   // таймер запускається після першого натискання
                started = true;
            }

            int x = rnd.Next(0, this.Width - button1.Width);
            int y = rnd.Next(0, this.Height - button1.Height);

            button1.Left = x;
            button1.Top = y;

            label1.Text = "Встиг!";
        }
        

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = "Не встиг!";
            timer1.Stop();
            button1.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        
        }
    }
}
