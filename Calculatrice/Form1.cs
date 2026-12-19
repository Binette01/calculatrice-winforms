using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculatrice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cmbOpérateur_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void bntCalculer_Click(object sender, EventArgs e)
        {
            double n1, n2;
            if (!double.TryParse(txtNombre1.Text, out n1) || !double.TryParse(txtNombre2.Text, out n2))
            {
                MessageBox.Show("Entrez deux nombres valides.");
                return;
            }

            if (cmbOperateur.SelectedItem == null)
            {
                MessageBox.Show("Choisissez un opérateur.");
                return;
            }

            string op = cmbOperateur.SelectedItem.ToString();
            double res = 0;

            if (op == "+") res = n1 + n2;
            else if (op == "-") res = n1 - n2;
            else if (op == "*") res = n1 * n2;
            else if (op == "/")
            {
                if (n2 == 0)
                {
                    MessageBox.Show("Division par zéro impossible.");
                    return;
                }
                res = n1 / n2;
            }

            txtResultat.Text = res.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtNombre1.Clear();
            txtNombre2.Clear();
            txtResultat.Clear();
            txtNombre1.Focus();
        }
    }
}
