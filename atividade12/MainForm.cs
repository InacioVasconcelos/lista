
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade12
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void Button1btnVerificarClick(object sender, EventArgs e)
		{
	int numero = int.Parse(txtNumero.Text);

    if (numero % 2 == 0)
        lblResultado.Text = "Número par";
    else
        lblResultado.Text = "Número ímpar";

		}
	}
}
