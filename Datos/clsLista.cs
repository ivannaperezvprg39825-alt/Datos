/*
 * Creado por SharpDevelop.
 * Usuario: elmak
 * Fecha: 01/12/2026
 * Hora: 07:57 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Datos
{
	/// <summary>
	/// Description of clsLista.
	/// </summary>
	public partial class clsLista : Form
	{
		public string Producto {get; set;}
		public double Precio {get; set;}
		public int Clave {get; set;}
		
		public clsLista(string producto, double precio, int clave)
		{
			Producto = producto;
			Precio = precio;
			Clave = clave;
			
		}
	}
}
