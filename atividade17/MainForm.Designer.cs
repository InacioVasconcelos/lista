/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade17
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnValidarAcesso;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.TextBox txtIdade;
		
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
			this.btnValidarAcesso = new System.Windows.Forms.Button();
			this.lblNome = new System.Windows.Forms.Label();
			this.lblIdade = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// btnValidarAcesso
			// 
			this.btnValidarAcesso.Location = new System.Drawing.Point(12, 259);
			this.btnValidarAcesso.Name = "btnValidarAcesso";
			this.btnValidarAcesso.Size = new System.Drawing.Size(75, 23);
			this.btnValidarAcesso.TabIndex = 0;
			this.btnValidarAcesso.Text = "Validar acesso";
			this.btnValidarAcesso.UseVisualStyleBackColor = true;
			this.btnValidarAcesso.Click += new System.EventHandler(this.BtnValidarAcessoClick);
			// 
			// lblNome
			// 
			this.lblNome.Location = new System.Drawing.Point(24, 29);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 1;
			this.lblNome.Text = "Nome:";
			// 
			// lblIdade
			// 
			this.lblIdade.Location = new System.Drawing.Point(3, 143);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(100, 23);
			this.lblIdade.TabIndex = 2;
			this.lblIdade.Text = "Idade:";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 334);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(112, 41);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(3, 75);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 20);
			this.txtNome.TabIndex = 4;
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(3, 187);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 20);
			this.txtIdade.TabIndex = 5;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(533, 467);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.lblNome);
			this.Controls.Add(this.btnValidarAcesso);
			this.Name = "MainForm";
			this.Text = "atividade17";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
