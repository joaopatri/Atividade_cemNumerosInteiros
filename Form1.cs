using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto_cem_numeros
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Limpa o ListBox
            lstNumeros.Items.Clear();
            int i = 1;
            while (i <= 100)
            {
                // Acrescenta o valor de i ao ListBox
                lstNumeros.Items.Add(i); i++;
            }
        }

		private void btnFor_Click(object sender, EventArgs e)
        {
            // Limpa o ListBox
            lstNumeros.Items.Clear();

			// Declaração da variavel controladora do laço
            int i;

            for (i = 1; i <= 100; i++)
            {
				// Acrescenta o valor de i ao ListBox
				lstNumeros.Items.Add(i);
			}
		}

        private void btnDo_Click(object sender, EventArgs e)
        {
			// Limpa o ListBox
            lstNumeros.Items.Clear();
            int i = 1;
            do
            {
				// Acrescenta o valor de i ao ListBox
				lstNumeros.Items.Add(i);
                i++;
            } while (i <= 100);
		}

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            lstNumeros.Items.Clear();
		}
    }
}
