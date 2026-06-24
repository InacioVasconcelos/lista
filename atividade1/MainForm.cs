using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade1
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			int numero;
	
		    if (int.TryParse(txtnumero.Text, out numero))
		    {
		        if (numero % 2 == 0)
		        {
		            lblresultado.Text = "O número é PAR.";
		        }
		        else
		        {
		            lblresultado.Text = "O número é ÍMPAR.";
		        }
		    }
		    else
		    {
		        lblresultado.Text = "Digite um número inteiro válido!";
		    }			
		}
		
	}
	
}

