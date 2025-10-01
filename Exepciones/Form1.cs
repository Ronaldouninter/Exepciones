using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exepciones
{
    public partial class FormExcepciones : Form
    {
        public FormExcepciones()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnDolares_Click(object sender, EventArgs e)
        {
            try
            {
                double num = Convert.ToDouble(Textbpesos.Text);
                MessageBox.Show($"Usted tiene {num / 20} dolares");
                Textbpesos.Text = "";


            }
            catch (Exception)
            {
                Textbpesos.Text = "";
                MessageBox.Show("Debe ingresar un numero");
                throw;
            }
        }

        private void btnBoliv_Click(object sender, EventArgs e)
        {
            try
            {
                double Num = Convert.ToDouble(Textbpesos.Text); 
                MessageBox.Show($"Usted tiene {Num * 9.78}Bolivares");
                Textbpesos.Text = "";
            }
            catch (Exception)
            {
                Textbpesos.Text = "";
                MessageBox.Show("Debe ingresar un numero");
                throw;
            }
        }

        private void btnYen_Click(object sender, EventArgs e)
        {
            try
            {
                double Num = Convert.ToDouble(Textbpesos.Text);
                MessageBox.Show($"Usted tiene {Num * 8.01}Yenes");
            }
            catch (Exception)
            {
                Textbpesos.Text = "";
                MessageBox.Show("Debe ingresar un numero");
                throw;
            }
        }

        private void btnEuros_Click(object sender, EventArgs e)
        {
            try
            {
                double Num = Convert.ToDouble(Textbpesos.Text);
                MessageBox.Show($"Usted tiene {Num / 24} Euros");
                Textbpesos.Text = "";
            }
            catch (Exception)
            {
                Textbpesos.Text = "";
                MessageBox.Show("Debe ingresar un numero");
                throw;
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
