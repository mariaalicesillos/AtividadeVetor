using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadeAppMali
{
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void tsmiex1_Click(object sender, EventArgs e)
        {
            frmex1 ex1 = new frmex1();
            Hide();
            ex1.Show();
        }

        private void tsminegativo_Click(object sender, EventArgs e)
        {
            frmexercicio2 ex2 = new frmexercicio2();
            Hide();
            ex2.Show();
        }

        private void tsmiex3_Click(object sender, EventArgs e)
        {
            frmex3 ex3 = new frmex3();
            Hide();
            ex3.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
