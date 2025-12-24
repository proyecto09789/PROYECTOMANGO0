using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTOBETA001
{
    public partial class Interfazprinc : Form
    {
        public Interfazprinc()
        {
            InitializeComponent();
        }

        private void Interfazprinc_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProcProductivida vent01 = new ProcProductivida();
            vent01.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 f1= new Form1();
            f1.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void btnusesculinarybenefis_Click(object sender, EventArgs e)
        {
            mangomayinterf mangven0001 = new mangomayinterf();
            mangven0001.Show();
            this.Hide();
        }
    }
}
