using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade11
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
			
		}
		void BtnCalcularEquacaoClick(object sender, EventArgs e)
		{
	    double a = double.Parse(txtValorA.Text);
    double b = double.Parse(txtValorB.Text);
    double c = double.Parse(txtValorC.Text);

    if (a == 0)
    {
        lblResultado.Text = "Não é equação do segundo grau";
    }
    else
    {
        double delta = (b * b) - (4 * a * c);

        if (delta < 0)
        {
            lblResultado.Text = "Não possui raízes reais";
        }
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

            lblResultado.Text =
                $"X1 = {x1:F2} | X2 = {x2:F2}";
        }
    }

		}
	}
}
