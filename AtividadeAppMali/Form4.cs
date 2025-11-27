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
    public partial class frmex3 : Form
    {
        public frmex3()
        {
            InitializeComponent();
        }

        private void txta_TextChanged(object sender, EventArgs e)
        {

        }

        double[] B = new double[30];

        private void btncalcularex3_Click(object sender, EventArgs e)
        {
            string[] entrada = txta.Lines;
            double[] A = new double[30];

            if(entrada.Length < 30)
            {
                MessageBox.Show("Por favor, insira apenas números");
                return;
            }
            for(int I = 0; I < 30; I++)
            {
                A[I] = Convert.ToDouble(entrada[I]);
                B[I] = Math.Pow(A[I], 3);
                txta.Text += A[I].ToString() + Environment.NewLine;
                txtb.Text += B[I].ToString() + Environment.NewLine;
            }
        }

        private void btnlimparex3_Click(object sender, EventArgs e)
        {
            txta.Clear();
            txtb.Clear();
            txta.Focus();
        }

        private void btnvoltarex3_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtpesquisar_TextChanged(object sender, EventArgs e)
        {
            string pesquisa = txtpesquisar.Text;
            txtb.Clear();

            for (int I = 0; I<30; I++)
            {
                if (B[I].ToString().Contains(pesquisa))
                {
                    txtb.Text = B[I].ToString() + Environment.NewLine;
                }
            }
        }
    }
}
