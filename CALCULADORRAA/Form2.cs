using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULADORRAA
{
	public partial class Form2 : Form
	{
		public Form2()
		{
			InitializeComponent();
		}
		private void BtnSuma_Click(object sender, EventArgs e)
		{
			int Num1 = int.Parse(textNum1.Text);
			int Num2 = int.Parse(TextNum2.Text);
			int suma = Num1 + Num2;
			MessageBox.Show("El Resultado de la suma es" + suma);
		}

		private void BtnResta_Click(object seder, EventArgs e)
		{
			int Num1 = int.Parse(textNum1.Text);
			int Num2 = int.Parse(TextNum2.Text);
			int resta = Num1 - Num2;
			MessageBox.Show("El Resultado de la resta es " + resta);
		}

		private void BtnDiv 
