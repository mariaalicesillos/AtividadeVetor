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
    public partial class frmexercicio2 : Form
    {
        public frmexercicio2()
        {
            InitializeComponent();
        }

        private void btnlimparex2_Click(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
            txta.Focus();
        }

        private void btnvoltarex2_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }

        private void btncalcularex2_Click(object sender, EventArgs e)
        {
            string[] entrada = txta.Lines;
            double[] A = new double[10];
            double[] B = new double[10];

            if(entrada.Length <10)
            {
                MessageBox.Show("Por favor, insira 10 números.");
                return;
            }



            for(int I = 0; I < 10; I++)
            {
                A[I] = Convert.ToDouble(entrada[I]);
                if (A[I] <0)
                {
                    MessageBox.Show("Insira apenas números positivos.");
                    return;
                }
                B[I] = A[I] * -1;
                txta.Text += A[I].ToString() + Environment.NewLine;
                txta.Text += B[I].ToString() + Environment.NewLine;
             }

        }
    }
}
