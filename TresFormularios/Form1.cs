using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TresFormularios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbMoneda.Items.Add("Dolares a Lempiras");
            cmbMoneda.Items.Add("Lempiras a Dolares");
        }

        private void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
 
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double cantidadi = Convert.ToDouble(txtCantidad.Text);

            if (cmbMoneda.Text == "Dolares a Lempiras") 
            {
                double cantidadf = cantidadi * 26.46;
                txtConversion.Text = Convert.ToString(cantidadf);
            }
            if (cmbMoneda.Text == "Lempiras a Dolares")
            {
                double cantidadf = cantidadi * 0.038;
                txtConversion.Text = Convert.ToString(cantidadf);
            }
        }
    }
}
