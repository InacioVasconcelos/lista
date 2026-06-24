using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade16
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnVerificarTemporadaClick(object sender, EventArgs e)
		{
	 string assinante = txtAssinante.Text.ToLower();
    string assistiu = txtAssistiu.Text.ToLower();

    if (assinante == "sim" && assistiu == "sim")
    {
        lblResultado.Text =
            "Ótimo, agora você pode assistir à nova temporada!";
    }
    else
    {
        lblResultado.Text =
            "Acesso não liberado.";
    }

		}
	}
}
