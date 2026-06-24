using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade7
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
			
		}
		void BtnVerificarDivisoresClick(object sender, EventArgs e)
		{
	 int numero = Convert.ToInt32(txtNumero.Text);

    string resultado = "";

    if (numero % 10 == 0)
    {
        resultado += "Divisível por 10\n";
    }

    if (numero % 5 == 0)
    {
        resultado += "Divisível por 5\n";
    }

    if (numero % 2 == 0)
    {
        resultado += "Divisível por 2";
    }

    if (resultado == "")
    {
        resultado = "Não é divisível por 10, 5 ou 2";
    }

    lblResultado.Text = resultado;
		}
	}
}
