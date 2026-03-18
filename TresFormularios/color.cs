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
    public partial class color : Form
    {
        public color()
        {
            InitializeComponent();
        }

        private void color_Load(object sender, EventArgs e)
        {
            cmdColor.Items.Add("Azul");
            cmdColor.Items.Add("Rojo");
            cmdColor.Items.Add("Verde");
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            string color = cmdColor.SelectedItem.ToString();
            if (cmdColor.Text == "Azul")
            {
                this.BackColor = Color.Blue;
            }
            else if (cmdColor.Text == "Rojo")
            {
                this.BackColor = Color.Red;
            }
            else if (cmdColor.Text == "Verde")
            {
                this.BackColor = Color.Green;
            }
        }

        private void color_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
