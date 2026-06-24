/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 08:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade4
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
		void BtnVerificarMetadeClick(object sender, EventArgs e)
		{
	double numero = Convert.ToDouble(txtNumero.Text);

    if (numero >= 20)
    {
        double metade = numero / 2;
        lblResultado.Text = "A metade do número é: " + metade;
    }
    else
    {
        lblResultado.Text = "A condição não foi atendida. O número deve ser maior que 20.";
    }
		}
	}
}
