using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade15
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnVerificarVagaClick(object sender, EventArgs e)
		{
	 string diploma = txtDiploma.Text.ToLower();
    int idade = int.Parse(txtIdade.Text);

    if (diploma == "sim" && idade > 21)
        lblResultado.Text =
            "Parabéns, você está qualificado para a vaga!";
    else
        lblResultado.Text =
            "Você não atende aos requisitos.";

		}
	}
}
