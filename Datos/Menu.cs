/*
 * Created by SharpDevelop.
 * User: CC2_PC05
 * Date: 01/12/2026
 * Time: 07:38 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Datos
{
	/// <summary>
	/// Description of Menu.
	/// </summary>
	public partial class Menu : Form
	{
		public Menu()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void GroupBox1Enter(object sender, EventArgs e)
		{
			
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
		    Productos x=new Productos();
			x.Show();
			this.Hide();	
		}
	}
}
