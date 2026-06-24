
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade10
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnClassificarCategoriaClick(object sender, EventArgs e)
		{
	 int idade = int.Parse(txtIdade.Text);

    if (idade >= 5 && idade <= 7)
        lblResultado.Text = "Infantil A";

    else if (idade >= 8 && idade <= 10)
        lblResultado.Text = "Infantil B";

    else if (idade >= 11 && idade <= 13)
        lblResultado.Text = "Juvenil A";

    else if (idade >= 14 && idade <= 17)
        lblResultado.Text = "Juvenil B";

    else if (idade >= 18)
        lblResultado.Text = "Sênior";

    else
        lblResultado.Text = "Idade inválida";

		}
	}
}
