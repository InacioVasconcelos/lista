/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 09:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade5
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.Button btnClassificarNumero;
		private System.Windows.Forms.TextBox txtNumero;
		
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
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblNumero = new System.Windows.Forms.Label();
			this.btnClassificarNumero = new System.Windows.Forms.Button();
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// lblResultado
			// 
			this.lblResultado.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblResultado.Location = new System.Drawing.Point(188, 154);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(230, 62);
			this.lblResultado.TabIndex = 0;
			this.lblResultado.Text = "Resultado";
			// 
			// lblNumero
			// 
			this.lblNumero.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNumero.Location = new System.Drawing.Point(12, 9);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(165, 23);
			this.lblNumero.TabIndex = 1;
			this.lblNumero.Text = "Digite um número:";
			// 
			// btnClassificarNumero
			// 
			this.btnClassificarNumero.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClassificarNumero.Location = new System.Drawing.Point(168, 70);
			this.btnClassificarNumero.Name = "btnClassificarNumero";
			this.btnClassificarNumero.Size = new System.Drawing.Size(205, 23);
			this.btnClassificarNumero.TabIndex = 2;
			this.btnClassificarNumero.Text = "Classificar";
			this.btnClassificarNumero.UseVisualStyleBackColor = true;
			this.btnClassificarNumero.Click += new System.EventHandler(this.BtnClassificarNumeroClick);
			// 
			// txtNumero
			// 
			this.txtNumero.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNumero.Location = new System.Drawing.Point(168, 6);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(198, 26);
			this.txtNumero.TabIndex = 3;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(691, 468);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.btnClassificarNumero);
			this.Controls.Add(this.lblNumero);
			this.Controls.Add(this.lblResultado);
			this.Name = "MainForm";
			this.Text = "atividade5";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
