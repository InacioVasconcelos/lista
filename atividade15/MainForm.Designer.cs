/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:37
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade15
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnVerificarVaga;
		private System.Windows.Forms.TextBox txtDiploma;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label lblDiploma;
		private System.Windows.Forms.Label lblIdade;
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
			this.btnVerificarVaga = new System.Windows.Forms.Button();
			this.txtDiploma = new System.Windows.Forms.TextBox();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblDiploma = new System.Windows.Forms.Label();
			this.lblIdade = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnVerificarVaga
			// 
			this.btnVerificarVaga.Location = new System.Drawing.Point(37, 276);
			this.btnVerificarVaga.Name = "btnVerificarVaga";
			this.btnVerificarVaga.Size = new System.Drawing.Size(160, 23);
			this.btnVerificarVaga.TabIndex = 0;
			this.btnVerificarVaga.Text = "Verificar qualificação";
			this.btnVerificarVaga.UseVisualStyleBackColor = true;
			this.btnVerificarVaga.Click += new System.EventHandler(this.BtnVerificarVagaClick);
			// 
			// txtDiploma
			// 
			this.txtDiploma.Location = new System.Drawing.Point(37, 73);
			this.txtDiploma.Name = "txtDiploma";
			this.txtDiploma.Size = new System.Drawing.Size(100, 20);
			this.txtDiploma.TabIndex = 1;
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(37, 196);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 2;
			// 
			// lblDiploma
			// 
			this.lblDiploma.Location = new System.Drawing.Point(37, 29);
			this.lblDiploma.Name = "lblDiploma";
			this.lblDiploma.Size = new System.Drawing.Size(242, 23);
			this.lblDiploma.TabIndex = 3;
			this.lblDiploma.Text = "Possui diploma de ensino superior? (sim/não):";
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(37, 128);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 4;
			this.lblIdade.Text = "Idade:";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(37, 329);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(133, 51);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(492, 440);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.lblDiploma);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.txtDiploma);
			this.Controls.Add(this.btnVerificarVaga);
			this.Name = "MainForm";
			this.Text = "atividade15";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
