
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade6
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnVerificarDivisibilidadeClick(object sender, EventArgs e)
		{
	 int numero;

    if (int.TryParse(txtNumero.Text, out numero))
    {
        if (numero % 3 == 0 && numero % 7 == 0)
        {
            lblResultado.Text = "Resultado: O número é divisível por 3 e por 7.";
        }
        else
        {
            lblResultado.Text = "Resultado: O número NÃO é divisível por 3 e por 7.";
        }
    }
    else
    {
        lblResultado.Text = "Digite um número válido!";
    }
		}
	}
}
