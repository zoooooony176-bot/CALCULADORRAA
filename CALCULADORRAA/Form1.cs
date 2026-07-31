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
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void BtnIngresar_Click(object sender, EventArgs e)
		{
			if (textUsuario.Text == "admin" && textContraseña.Text == "321")
			{
				this.Hide();
				Form2 app = new Form2();
				app.Show();


			}
			else
			{
				MessageBox.Show("sus Datos sonInvalidos por favor intente de nuevo");
			}
		}
	}
}
		}
	}
}
