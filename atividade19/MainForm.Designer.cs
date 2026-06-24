/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:49
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade19
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnVerificarDivisibilidade;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Label lblResultado;
		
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
			this.btnVerificarDivisibilidade = new System.Windows.Forms.Button();
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnVerificarDivisibilidade
			// 
			this.btnVerificarDivisibilidade.Location = new System.Drawing.Point(12, 134);
			this.btnVerificarDivisibilidade.Name = "btnVerificarDivisibilidade";
			this.btnVerificarDivisibilidade.Size = new System.Drawing.Size(147, 39);
			this.btnVerificarDivisibilidade.TabIndex = 0;
			this.btnVerificarDivisibilidade.Text = "Verificar divisibilidade";
			this.btnVerificarDivisibilidade.UseVisualStyleBackColor = true;
			// 
			// lblNumero
			// 
			this.lblNumero.Location = new System.Drawing.Point(27, 25);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(132, 29);
			this.lblNumero.TabIndex = 1;
			this.lblNumero.Text = "Número inteiro:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(12, 75);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(139, 20);
			this.txtNumero.TabIndex = 2;
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 215);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(129, 60);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(477, 401);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Controls.Add(this.btnVerificarDivisibilidade);
			this.Name = "MainForm";
			this.Text = "atividade19";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
