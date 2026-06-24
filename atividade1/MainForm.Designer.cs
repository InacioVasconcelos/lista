/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 08:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace atividade1
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblnumero;
		private System.Windows.Forms.TextBox txtnumero;
		public System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.Button Btnverificar;
		private System.Windows.Forms.Button button1;
		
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
			this.lblnumero = new System.Windows.Forms.Label();
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.lblresultado = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblnumero
			// 
			this.lblnumero.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblnumero.Location = new System.Drawing.Point(286, 26);
			this.lblnumero.Name = "lblnumero";
			this.lblnumero.Size = new System.Drawing.Size(118, 38);
			this.lblnumero.TabIndex = 0;
			this.lblnumero.Text = "digite um numero";
			// 
			// txtnumero
			// 
			this.txtnumero.Location = new System.Drawing.Point(286, 67);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(109, 20);
			this.txtnumero.TabIndex = 1;
			// 
			// lblresultado
			// 
			this.lblresultado.Location = new System.Drawing.Point(286, 150);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(109, 23);
			this.lblresultado.TabIndex = 3;
			this.lblresultado.Text = "o resultado e: ";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(474, 249);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 4;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(808, 465);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.lblnumero);
			this.Name = "MainForm";
			this.Text = "atividade1";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
