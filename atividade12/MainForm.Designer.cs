/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:25
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade12
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button button1btnVerificar;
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
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.button1btnVerificar = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.Location = new System.Drawing.Point(30, 32);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(100, 23);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(12, 86);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(100, 20);
			this.txtNumero.TabIndex = 1;
			// 
			// button1btnVerificar
			// 
			this.button1btnVerificar.Location = new System.Drawing.Point(12, 160);
			this.button1btnVerificar.Name = "button1btnVerificar";
			this.button1btnVerificar.Size = new System.Drawing.Size(75, 23);
			this.button1btnVerificar.TabIndex = 2;
			this.button1btnVerificar.Text = "Verificar";
			this.button1btnVerificar.UseVisualStyleBackColor = true;
			this.button1btnVerificar.Click += new System.EventHandler(this.Button1btnVerificarClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 235);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(165, 76);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(486, 422);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.button1btnVerificar);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Name = "MainForm";
			this.Text = "atividade12";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
