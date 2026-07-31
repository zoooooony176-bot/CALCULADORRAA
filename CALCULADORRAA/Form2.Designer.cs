namespace CALCULADORRAA
{
	partial class Form2
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.BtnSuma = new System.Windows.Forms.Button();
			this.BtnResta = new System.Windows.Forms.Button();
			this.BtnDiv = new System.Windows.Forms.Button();
			this.textNum1 = new System.Windows.Forms.TextBox();
			this.TextNum2 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.BtnPro = new System.Windows.Forms.Button();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.TextNum3 = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// BtnSuma
			// 
			this.BtnSuma.BackColor = System.Drawing.Color.Lime;
			this.BtnSuma.Location = new System.Drawing.Point(418, 62);
			this.BtnSuma.Name = "BtnSuma";
			this.BtnSuma.Size = new System.Drawing.Size(75, 23);
			this.BtnSuma.TabIndex = 0;
			this.BtnSuma.Text = "suma";
			this.BtnSuma.UseVisualStyleBackColor = false;
			this.BtnSuma.Click += new System.EventHandler(this.BtnSuma_Click);
			// 
			// BtnResta
			// 
			this.BtnResta.BackColor = System.Drawing.Color.Blue;
			this.BtnResta.Location = new System.Drawing.Point(418, 109);
			this.BtnResta.Name = "BtnResta";
			this.BtnResta.Size = new System.Drawing.Size(75, 23);
			this.BtnResta.TabIndex = 1;
			this.BtnResta.Text = "resta";
			this.BtnResta.UseVisualStyleBackColor = false;
			// 
			// BtnDiv
			// 
			this.BtnDiv.BackColor = System.Drawing.Color.Yellow;
			this.BtnDiv.Location = new System.Drawing.Point(418, 162);
			this.BtnDiv.Name = "BtnDiv";
			this.BtnDiv.Size = new System.Drawing.Size(75, 23);
			this.BtnDiv.TabIndex = 2;
			this.BtnDiv.Text = "division ";
			this.BtnDiv.UseVisualStyleBackColor = false;
			this.BtnDiv.Click += new System.EventHandler(this.button3_Click);
			// 
			// textNum1
			// 
			this.textNum1.Location = new System.Drawing.Point(129, 63);
			this.textNum1.Name = "textNum1";
			this.textNum1.Size = new System.Drawing.Size(100, 22);
			this.textNum1.TabIndex = 3;
			this.textNum1.Text = "num1";
			// 
			// TextNum2
			// 
			this.TextNum2.Location = new System.Drawing.Point(129, 109);
			this.TextNum2.Name = "TextNum2";
			this.TextNum2.Size = new System.Drawing.Size(100, 22);
			this.TextNum2.TabIndex = 4;
			this.TextNum2.Text = "num2";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.SteelBlue;
			this.label1.Location = new System.Drawing.Point(238, 20);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(186, 16);
			this.label1.TabIndex = 5;
			this.label1.Text = "Bienvenidos a mi Calculadora";
			// 
			// BtnPro
			// 
			this.BtnPro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.BtnPro.Location = new System.Drawing.Point(418, 233);
			this.BtnPro.Name = "BtnPro";
			this.BtnPro.Size = new System.Drawing.Size(75, 23);
			this.BtnPro.TabIndex = 6;
			this.BtnPro.Text = "producto";
			this.BtnPro.UseVisualStyleBackColor = false;
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
			// 
			// TextNum3
			// 
			this.TextNum3.Location = new System.Drawing.Point(129, 164);
			this.TextNum3.Name = "TextNum3";
			this.TextNum3.Size = new System.Drawing.Size(100, 22);
			this.TextNum3.TabIndex = 8;
			this.TextNum3.Text = "num3";
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.TextNum3);
			this.Controls.Add(this.BtnPro);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.TextNum2);
			this.Controls.Add(this.textNum1);
			this.Controls.Add(this.BtnDiv);
			this.Controls.Add(this.BtnResta);
			this.Controls.Add(this.BtnSuma);
			this.Name = "Form2";
			this.Text = "Form2";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button BtnSuma;
		private System.Windows.Forms.Button BtnResta;
		private System.Windows.Forms.Button BtnDiv;
		private System.Windows.Forms.TextBox textNum1;
		private System.Windows.Forms.TextBox TextNum2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button BtnPro;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.TextBox TextNum3;
	}
}