using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade18
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
			
		}
		void BtnPrepararCafeClick(object sender, EventArgs e)
		{
	 string acucar = txtAcucar.Text.ToLower();
    string leite = txtLeite.Text.ToLower();

    if (acucar == "sim" || leite == "sim")
        lblResultado.Text =
            "Café com adicional preparado!";
    else
        lblResultado.Text =
            "Café preparado sem adicionais.";

		}
	}
}
