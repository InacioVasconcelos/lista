
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace atividade3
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
		
		
			
	void BtnVerificarSituacaoClick(object sender, EventArgs e)
{
	string nome;
	double nota1, nota2, nota3, media;
	string situacao;

	nome = txtNome.Text;

	nota1 = double.Parse(txtNota1.Text);
	nota2 = double.Parse(txtNota2.Text);
	nota3 = double.Parse(txtNota3.Text);

	media = (nota1 + nota2 + nota3) / 3;

	if (media >= 7)
	{
		situacao = "Aprovado";
	}
	else if (media <= 5)
	{
		situacao = "Reprovado";
	}
	else
	{
		situacao = "Recuperação";
	}

	lblResultado.Text =
		"Aluno: " + nome +
		"\nMédia: " + media.ToString("F1") +
		"\nSituação: " + situacao;
}
		}
	}

