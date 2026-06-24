using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade14
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnVerificarCompraClick(object sender, EventArgs e)
		{
	string carro = txtDesejoCarro.Text.ToLower();
    string dinheiro = txtDinheiro.Text.ToLower();

    if (carro == "sim" && dinheiro == "sim")
        lblResultado.Text =
            "Parabéns, você pode comprar um carro novo!";
    else
        lblResultado.Text =
            "Ainda não é possível comprar o carro.";

		}
	}
}
