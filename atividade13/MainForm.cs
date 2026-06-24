using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade13
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnVerificarDirecaoClick(object sender, EventArgs e)
		{
	int idade = int.Parse(txtIdade.Text);
    string carteira = txtCarteira.Text.ToLower();

    if (idade >= 18 && carteira == "sim")
        lblResultado.Text = "Você pode dirigir";
    else
        lblResultado.Text = "Você não pode dirigir";

		}
	}
}
