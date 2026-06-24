using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade8
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void BtnEncontrarMaiorClick(object sender, EventArgs e)
		{
	 int numero1 = Convert.ToInt32(txtNumero1.Text);
    int numero2 = Convert.ToInt32(txtNumero2.Text);
    int numero3 = Convert.ToInt32(txtNumero3.Text);

    int maior;

    if (numero1 > numero2 && numero1 > numero3)
    {
        maior = numero1;
    }
    else if (numero2 > numero1 && numero2 > numero3)
    {
        maior = numero2;
    }
    else
    {
        maior = numero3;
    }

    lblResultado.Text = "Maior número: " + maior;
		}
	}
}
