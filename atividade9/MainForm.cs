
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade9
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void BtnOrdenarDecrescenteClick(object sender, EventArgs e)
		{
	 int n1 = int.Parse(txtNumero1.Text);
    int n2 = int.Parse(txtNumero2.Text);
    int n3 = int.Parse(txtNumero3.Text);

    int[] numeros = { n1, n2, n3 };

    Array.Sort(numeros);
    Array.Reverse(numeros);

    lblResultado.Text = $"{numeros[0]} - {numeros[1]} - {numeros[2]}";

		}
	}
}
