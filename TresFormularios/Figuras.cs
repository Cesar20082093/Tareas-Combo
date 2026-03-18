using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TresFormularios
{
    public partial class Figuras : Form
    {
        public Figuras()
        {
            InitializeComponent();
        }

        private void Figuras_Load(object sender, EventArgs e)
        {
            cmbM.Items.Add("Cuadrado");
            cmbM.Items.Add("Triangulo");
            cmbM.Items.Add("Rectángulo");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            

            if (cmbM.Text == "Cuadrado")
            {
                txtBase.Enabled = false;
                txtAltura.Enabled = false;
                double Lado = Convert.ToDouble(txtLado.Text);
                double area = Lado * Lado;
                txtArea.Text =  Convert.ToString(area);
            }
            else if (cmbM.Text == "Triangulo")
            {
                txtLado.Enabled = false;
                double Altura = Convert.ToDouble(txtAltura.Text);
                double Base = Convert.ToDouble(txtBase.Text);
                double area = (Base * Altura) / 2;
                txtArea.Text = Convert.ToString(area);
            }
            else if (cmbM.Text == "Rectángulo")
            {
                txtLado.Enabled = false;
                double Altura = Convert.ToDouble(txtAltura.Text);
                double Base = Convert.ToDouble(txtBase.Text);
                double area = (Base * Altura);
                txtArea.Text = Convert.ToString(area);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtLado.Text = "";
            txtBase.Text = "";
            txtAltura.Text = "";
            txtArea.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
