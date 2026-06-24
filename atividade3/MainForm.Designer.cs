/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 09:57
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade3
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.Label lblNota1;
		private System.Windows.Forms.Label lblNota2;
		private System.Windows.Forms.Label lblNota3;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.TextBox txtNota2;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.TextBox txtNota3;
		private System.Windows.Forms.TextBox txtNota1;
		private System.Windows.Forms.Button btnVerificarSituacao;
		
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
			this.lblNome = new System.Windows.Forms.Label();
			this.lblNota1 = new System.Windows.Forms.Label();
			this.lblNota2 = new System.Windows.Forms.Label();
			this.lblNota3 = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.txtNota2 = new System.Windows.Forms.TextBox();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.txtNota3 = new System.Windows.Forms.TextBox();
			this.txtNota1 = new System.Windows.Forms.TextBox();
			this.btnVerificarSituacao = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNome.Location = new System.Drawing.Point(12, 9);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Nome:";
			// 
			// lblNota1
			// 
			this.lblNota1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNota1.Location = new System.Drawing.Point(12, 77);
			this.lblNota1.Name = "lblNota1";
			this.lblNota1.Size = new System.Drawing.Size(100, 23);
			this.lblNota1.TabIndex = 1;
			this.lblNota1.Text = "Primeira nota:";
			// 
			// lblNota2
			// 
			this.lblNota2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNota2.Location = new System.Drawing.Point(12, 148);
			this.lblNota2.Name = "lblNota2";
			this.lblNota2.Size = new System.Drawing.Size(100, 23);
			this.lblNota2.TabIndex = 2;
			this.lblNota2.Text = "Segunda nota:";
			// 
			// lblNota3
			// 
			this.lblNota3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNota3.Location = new System.Drawing.Point(12, 217);
			this.lblNota3.Name = "lblNota3";
			this.lblNota3.Size = new System.Drawing.Size(100, 23);
			this.lblNota3.TabIndex = 3;
			this.lblNota3.Text = "Terceira nota:";
			// 
			// lblResultado
			// 
			this.lblResultado.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblResultado.Location = new System.Drawing.Point(2, 368);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(239, 110);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.Text = "Resultado";
			// 
			// txtNota2
			// 
			this.txtNota2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNota2.Location = new System.Drawing.Point(108, 145);
			this.txtNota2.Name = "txtNota2";
			this.txtNota2.Size = new System.Drawing.Size(100, 26);
			this.txtNota2.TabIndex = 5;
			// 
			// txtNome
			// 
			this.txtNome.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNome.Location = new System.Drawing.Point(108, 6);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 26);
			this.txtNome.TabIndex = 6;
			// 
			// txtNota3
			// 
			this.txtNota3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNota3.Location = new System.Drawing.Point(108, 214);
			this.txtNota3.Name = "txtNota3";
			this.txtNota3.Size = new System.Drawing.Size(100, 26);
			this.txtNota3.TabIndex = 7;
			// 
			// txtNota1
			// 
			this.txtNota1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNota1.Location = new System.Drawing.Point(108, 74);
			this.txtNota1.Name = "txtNota1";
			this.txtNota1.Size = new System.Drawing.Size(100, 26);
			this.txtNota1.TabIndex = 8;
			// 
			// btnVerificarSituacao
			// 
			this.btnVerificarSituacao.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnVerificarSituacao.Location = new System.Drawing.Point(45, 276);
			this.btnVerificarSituacao.Name = "btnVerificarSituacao";
			this.btnVerificarSituacao.Size = new System.Drawing.Size(209, 75);
			this.btnVerificarSituacao.TabIndex = 9;
			this.btnVerificarSituacao.Text = "Verificar situação";
			this.btnVerificarSituacao.UseVisualStyleBackColor = true;
			this.btnVerificarSituacao.Click += new System.EventHandler(this.BtnVerificarSituacaoClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(822, 469);
			this.Controls.Add(this.btnVerificarSituacao);
			this.Controls.Add(this.txtNota1);
			this.Controls.Add(this.txtNota3);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.txtNota2);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblNota3);
			this.Controls.Add(this.lblNota2);
			this.Controls.Add(this.lblNota1);
			this.Controls.Add(this.lblNome);
			this.Name = "MainForm";
			this.Text = "atividade3";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
