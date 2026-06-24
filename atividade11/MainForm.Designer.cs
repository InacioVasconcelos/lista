/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 09:34
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade11
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblValorA;
		private System.Windows.Forms.Label lblValorB;
		private System.Windows.Forms.Label lblValorC;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.TextBox txtValorA;
		private System.Windows.Forms.TextBox txtValorB;
		private System.Windows.Forms.TextBox txtValorC;
		private System.Windows.Forms.Button btnCalcularEquacao;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblValorA = new System.Windows.Forms.Label();
			this.lblValorB = new System.Windows.Forms.Label();
			this.lblValorC = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.txtValorA = new System.Windows.Forms.TextBox();
			this.txtValorB = new System.Windows.Forms.TextBox();
			this.txtValorC = new System.Windows.Forms.TextBox();
			this.btnCalcularEquacao = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblValorA
			// 
			this.lblValorA.Location = new System.Drawing.Point(32, 34);
			this.lblValorA.Name = "lblValorA";
			this.lblValorA.Size = new System.Drawing.Size(100, 23);
			this.lblValorA.TabIndex = 0;
			this.lblValorA.Text = "Valor de a:";
			// 
			// lblValorB
			// 
			this.lblValorB.Location = new System.Drawing.Point(22, 117);
			this.lblValorB.Name = "lblValorB";
			this.lblValorB.Size = new System.Drawing.Size(100, 23);
			this.lblValorB.TabIndex = 1;
			this.lblValorB.Text = "Valor de b:";
			// 
			// lblValorC
			// 
			this.lblValorC.Location = new System.Drawing.Point(22, 212);
			this.lblValorC.Name = "lblValorC";
			this.lblValorC.Size = new System.Drawing.Size(100, 23);
			this.lblValorC.TabIndex = 2;
			this.lblValorC.Text = "Valor de c:";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 359);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(163, 63);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado";
			// 
			// txtValorA
			// 
			this.txtValorA.Location = new System.Drawing.Point(22, 60);
			this.txtValorA.Name = "txtValorA";
			this.txtValorA.Size = new System.Drawing.Size(100, 20);
			this.txtValorA.TabIndex = 4;
			// 
			// txtValorB
			// 
			this.txtValorB.Location = new System.Drawing.Point(22, 167);
			this.txtValorB.Name = "txtValorB";
			this.txtValorB.Size = new System.Drawing.Size(100, 20);
			this.txtValorB.TabIndex = 5;
			// 
			// txtValorC
			// 
			this.txtValorC.Location = new System.Drawing.Point(22, 271);
			this.txtValorC.Name = "txtValorC";
			this.txtValorC.Size = new System.Drawing.Size(100, 20);
			this.txtValorC.TabIndex = 6;
			// 
			// btnCalcularEquacao
			// 
			this.btnCalcularEquacao.Location = new System.Drawing.Point(22, 324);
			this.btnCalcularEquacao.Name = "btnCalcularEquacao";
			this.btnCalcularEquacao.Size = new System.Drawing.Size(75, 23);
			this.btnCalcularEquacao.TabIndex = 7;
			this.btnCalcularEquacao.Text = "Calcular raízes";
			this.btnCalcularEquacao.UseVisualStyleBackColor = true;
			this.btnCalcularEquacao.Click += new System.EventHandler(this.BtnCalcularEquacaoClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(509, 431);
			this.Controls.Add(this.btnCalcularEquacao);
			this.Controls.Add(this.txtValorC);
			this.Controls.Add(this.txtValorB);
			this.Controls.Add(this.txtValorA);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblValorC);
			this.Controls.Add(this.lblValorB);
			this.Controls.Add(this.lblValorA);
			this.Name = "MainForm";
			this.Text = "atividade11";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
