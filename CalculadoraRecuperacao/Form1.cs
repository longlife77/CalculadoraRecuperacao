using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraRecuperacao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            if (txbNumero1.Text == "")
            {
                MessageBox.Show("Preencha o número 1: ", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txbNumero2.Text == "")
            {
                MessageBox.Show("Preencha o número 2: ", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                {
                    double n1 = double.Parse(txbNumero1.Text);
                    double n2 = double.Parse(txbNumero2.Text);
                    double resultado = 0;

                    if (rabSoma.Checked)
                    {
                        resultado = n1 + n2;
                    }
                    else if (rabSubtracao.Checked)
                    {
                        resultado = n1 - n2;
                    }
                    else if (rabMultiplicacao.Checked)
                    {
                        resultado = n1 * n2;
                    }
                    else if (rabDivisao.Checked)
                    {
                        if (n2 != 0)

                        {

                            resultado = n1 / n2;

                        }

                        else

                        {

                            MessageBox.Show("Impossível dividir por zero!", "Erro!",

                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                    else
                    {
                        MessageBox.Show("Digite uma opção válida!");
                    }
                    lblResultado.Text = resultado.ToString();
                }
            }
        }
    }
}
