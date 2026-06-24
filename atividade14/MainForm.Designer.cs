/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:34
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade14
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblDesejoCarro;
		private System.Windows.Forms.Label lblDinheiro;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Button btnVerificarCompra;
		private System.Windows.Forms.TextBox txtDesejoCarro;
		private System.Windows.Forms.TextBox txtDinheiro;
		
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
			this.lblDesejoCarro = new System.Windows.Forms.Label();
			this.lblDinheiro = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.btnVerificarCompra = new System.Windows.Forms.Button();
			this.txtDesejoCarro = new System.Windows.Forms.TextBox();
			this.txtDinheiro = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// lblDesejoCarro
			// 
			this.lblDesejoCarro.Location = new System.Drawing.Point(40, 22);
			this.lblDesejoCarro.Name = "lblDesejoCarro";
			this.lblDesejoCarro.Size = new System.Drawing.Size(236, 23);
			this.lblDesejoCarro.TabIndex = 0;
			this.lblDesejoCarro.Text = "Deseja comprar um carro novo? (sim/não):";
			// 
			// lblDinheiro
			// 
			this.lblDinheiro.Location = new System.Drawing.Point(31, 137);
			this.lblDinheiro.Name = "lblDinheiro";
			this.lblDinheiro.Size = new System.Drawing.Size(205, 23);
			this.lblDinheiro.TabIndex = 1;
			this.lblDinheiro.Text = "Tem dinheiro suficiente? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(40, 298);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(182, 68);
			this.lblResultado.TabIndex = 2;
			this.lblResultado.Text = "Resultado";
			// 
			// btnVerificarCompra
			// 
			this.btnVerificarCompra.Location = new System.Drawing.Point(31, 244);
			this.btnVerificarCompra.Name = "btnVerificarCompra";
			this.btnVerificarCompra.Size = new System.Drawing.Size(171, 23);
			this.btnVerificarCompra.TabIndex = 3;
			this.btnVerificarCompra.Text = "Verificar compra";
			this.btnVerificarCompra.UseVisualStyleBackColor = true;
			this.btnVerificarCompra.Click += new System.EventHandler(this.BtnVerificarCompraClick);
			// 
			// txtDesejoCarro
			// 
			this.txtDesejoCarro.Location = new System.Drawing.Point(40, 63);
			this.txtDesejoCarro.Name = "txtDesejoCarro";
			this.txtDesejoCarro.Size = new System.Drawing.Size(100, 20);
			this.txtDesejoCarro.TabIndex = 4;
			// 
			// txtDinheiro
			// 
			this.txtDinheiro.Location = new System.Drawing.Point(31, 184);
			this.txtDinheiro.Name = "txtDinheiro";
			this.txtDinheiro.Size = new System.Drawing.Size(100, 20);
			this.txtDinheiro.TabIndex = 5;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(426, 458);
			this.Controls.Add(this.txtDinheiro);
			this.Controls.Add(this.txtDesejoCarro);
			this.Controls.Add(this.btnVerificarCompra);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblDinheiro);
			this.Controls.Add(this.lblDesejoCarro);
			this.Name = "MainForm";
			this.Text = "atividade14";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
