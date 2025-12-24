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
    public partial class ProcProductivida : Form
    {
        public ProcProductivida()
        {
            InitializeComponent();
        }

        private void promenuregre_Click(object sender, EventArgs e)
        {
            Interfazprinc ven04 = new Interfazprinc();
            ven04.Show();
            this.Hide();
        }
    }
}
