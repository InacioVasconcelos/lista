using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade_2
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}

		void BtnCalcularMediaClick(object sender, EventArgs e)
		{
			string nome;
			double nota1, nota2, nota3, resultado;

			nota1 = double.Parse(txtNota1.Text);
			nota2 = double.Parse(txtNota2.Text);
			nota3 = double.Parse(txtNota3.Text);

			nome = txtNome.Text;

			resultado = (nota1 + nota2 + nota3) / 3;

			if (resultado >= 7)
			{
				lblResultado.Text =
					"Aluno: " + nome +
					"\nResultado: " + resultado.ToString("F2") +
					"\nStatus: Aprovado";
			}
			else
			{
				lblResultado.Text =
					"Aluno: " + nome +
					"\nResultado: " + resultado.ToString("F2") +
					"\nStatus: Reprovado";
			}
		}
	}
}