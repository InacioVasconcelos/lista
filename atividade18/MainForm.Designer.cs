/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 10:46
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade18
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnPrepararCafe;
		private System.Windows.Forms.Label lblAcucar;
		private System.Windows.Forms.TextBox txtAcucar;
		private System.Windows.Forms.TextBox txtLeite;
		private System.Windows.Forms.Label lblLeite;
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
			this.btnPrepararCafe = new System.Windows.Forms.Button();
			this.lblAcucar = new System.Windows.Forms.Label();
			this.txtAcucar = new System.Windows.Forms.TextBox();
			this.txtLeite = new System.Windows.Forms.TextBox();
			this.lblLeite = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnPrepararCafe
			// 
			this.btnPrepararCafe.Location = new System.Drawing.Point(12, 212);
			this.btnPrepararCafe.Name = "btnPrepararCafe";
			this.btnPrepararCafe.Size = new System.Drawing.Size(175, 23);
			this.btnPrepararCafe.TabIndex = 0;
			this.btnPrepararCafe.Text = "Preparar café";
			this.btnPrepararCafe.UseVisualStyleBackColor = true;
			this.btnPrepararCafe.Click += new System.EventHandler(this.BtnPrepararCafeClick);
			// 
			// lblAcucar
			// 
			this.lblAcucar.Location = new System.Drawing.Point(12, 9);
			this.lblAcucar.Name = "lblAcucar";
			this.lblAcucar.Size = new System.Drawing.Size(198, 23);
			this.lblAcucar.TabIndex = 1;
			this.lblAcucar.Text = "Deseja adicionar açúcar? (sim/não):";
			// 
			// txtAcucar
			// 
			this.txtAcucar.Location = new System.Drawing.Point(12, 47);
			this.txtAcucar.Name = "txtAcucar";
			this.txtAcucar.Size = new System.Drawing.Size(100, 20);
			this.txtAcucar.TabIndex = 2;
			// 
			// txtLeite
			// 
			this.txtLeite.Location = new System.Drawing.Point(12, 146);
			this.txtLeite.Name = "txtLeite";
			this.txtLeite.Size = new System.Drawing.Size(100, 20);
			this.txtLeite.TabIndex = 3;
			// 
			// lblLeite
			// 
			this.lblLeite.Location = new System.Drawing.Point(12, 85);
			this.lblLeite.Name = "lblLeite";
			this.lblLeite.Size = new System.Drawing.Size(175, 23);
			this.lblLeite.TabIndex = 4;
			this.lblLeite.Text = "Deseja adicionar leite? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 274);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(198, 67);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado ";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(469, 389);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblLeite);
			this.Controls.Add(this.txtLeite);
			this.Controls.Add(this.txtAcucar);
			this.Controls.Add(this.lblAcucar);
			this.Controls.Add(this.btnPrepararCafe);
			this.Name = "MainForm";
			this.Text = "atividade18";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
