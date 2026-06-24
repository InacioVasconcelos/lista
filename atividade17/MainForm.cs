using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade17
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		
		}
		void BtnValidarAcessoClick(object sender, EventArgs e)
		{
	string nome = txtNome.Text;
    int idade = int.Parse(txtIdade.Text);

    if (nome.Length > 3 && idade >= 18)
        lblResultado.Text = "Acesso permitido";
    else
        lblResultado.Text = "Acesso negado";

		}
	}
}
