namespace CALCULADORRAA
{
	partial class Form1
	{
		/// <summary>
		/// Variable del diseñador necesaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Limpiar los recursos que se estén usando.
		/// </summary>
		/// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Código generado por el Diseñador de Windows Forms

		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido de este método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
			this.textuser1 = new System.Windows.Forms.TextBox();
			this.txtconclave = new System.Windows.Forms.TextBox();
			this.Lbl1 = new System.Windows.Forms.Label();
			this.Lbl2 = new System.Windows.Forms.Label();
			this.BtnIngresar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// textuser1
			// 
			this.textuser1.Location = new System.Drawing.Point(182, 221);
			this.textuser1.Name = "textuser1";
			this.textuser1.Size = new System.Drawing.Size(100, 22);
			this.textuser1.TabIndex = 0;
			this.textuser1.Text = "textuser1";
			// 
			// txtconclave
			// 
			this.txtconclave.Location = new System.Drawing.Point(453, 221);
			this.txtconclave.Name = "txtconclave";
			this.txtconclave.Size = new System.Drawing.Size(100, 22);
			this.txtconclave.TabIndex = 1;
			this.txtconclave.Text = "txtconclave";
			// 
			// Lbl1
			// 
			this.Lbl1.AutoSize = true;
			this.Lbl1.Location = new System.Drawing.Point(238, 144);
			this.Lbl1.Name = "Lbl1";
			this.Lbl1.Size = new System.Drawing.Size(50, 16);
			this.Lbl1.TabIndex = 2;
			this.Lbl1.Text = "jessica";
			// 
			// Lbl2
			// 
			this.Lbl2.AutoSize = true;
			this.Lbl2.Location = new System.Drawing.Point(453, 143);
			this.Lbl2.Name = "Lbl2";
			this.Lbl2.Size = new System.Drawing.Size(35, 16);
			this.Lbl2.TabIndex = 3;
			this.Lbl2.Text = "5444";
			// 
			// BtnIngresar
			// 
			this.BtnIngresar.Location = new System.Drawing.Point(329, 276);
			this.BtnIngresar.Name = "BtnIngresar";
			this.BtnIngresar.Size = new System.Drawing.Size(75, 23);
			this.BtnIngresar.TabIndex = 4;
			this.BtnIngresar.Text = "ingresar";
			this.BtnIngresar.UseVisualStyleBackColor = true;
			this.BtnIngresar.Click += new System.EventHandler(this.BtnIngresar_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.BtnIngresar);
			this.Controls.Add(this.Lbl2);
			this.Controls.Add(this.Lbl1);
			this.Controls.Add(this.txtconclave);
			this.Controls.Add(this.textuser1);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox textuser1;
		private System.Windows.Forms.TextBox txtconclave;
		private System.Windows.Forms.Label Lbl1;
		private System.Windows.Forms.Label Lbl2;
		private System.Windows.Forms.Button BtnIngresar;
	}
}

