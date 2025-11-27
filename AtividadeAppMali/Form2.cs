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
    public partial class frmex1 : Form
    {
        public frmex1()
        {
            InitializeComponent();
        }

        private void btncalcularex1_Click(object sender, EventArgs e)
        {
            string[] entrada = txta.Lines;
            double[] A = new double[15];
            double[] B = new double[15];
            if (entrada.Length < 15)
            {
                MessageBox.Show("Por favor, insire 15 números.");
                return;
            }
            for (int I = 0; I < 15; I++)
            {
                A[I] = Convert.ToDouble(entrada[I]);
                B[I] = Math.Pow(A[I], 2);
                txta.Text += A[I].ToString() + Environment.NewLine;
                txtb.Text += B[I].ToString() + Environment.NewLine;
            }
        }

        private void btnlimparex1_Click(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
            txta.Focus();
        }

        private void btnvoltarex1_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }
    }
}
