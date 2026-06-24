
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade5
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
			
		}
		void BtnClassificarNumeroClick(object sender, EventArgs e)
		{
	 double numero;

    if (double.TryParse(txtNumero.Text, out numero))
    {
        if (numero > 0)
        {
            lblResultado.Text = "Resultado: Número Positivo";
        }
        else if (numero < 0)
        {
            lblResultado.Text = "Resultado: Número Negativo";
        }
        else
        {
            lblResultado.Text = "Resultado: Número Nulo";
        }
    }
    else
    {
        lblResultado.Text = "Digite um número válido!";
    }
		}
	}
}
