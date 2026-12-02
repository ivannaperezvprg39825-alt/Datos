/*
 * Created by SharpDevelop.
 * User: CC2_PC05
 * Date: 01/12/2026
 * Time: 07:34 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Datos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void TextBox2TextChanged(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			if(txtContraseña.Text == "12345" && txtUsuario.Text == "tu_usuario")
			{
				Menu f=new Menu();
				f.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("LA CONTRASEÑA Y EL NOMBRE DE USUARIO SON INCORRECTO, INTENTA DE NEUVO");
			}
		}
	}
}
