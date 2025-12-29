/*
 * Criado por SharpDevelop.
 * Usuário: João Pedro
 * Data: 25/09/2025
 * Hora: 01:24
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace geredorsenha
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
		int l,l2,l3,l4,l5,l6,l7, c, c2,c3,c4,c5,c6; //senha 13
		string senha;

		string [] letras = {"A","B","C","D","E","F","G","H","I","J","K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z"};
		string[] caracter = {"!","@","#","$","%","&","*","?", "~", "/", "-", "'"};
		
    	Random letra = new Random();
    	Random caracte = new Random();
    	
		void Button1Click(object sender, EventArgs e)
		{
	    	l = letra.Next(0, letras.Length);
	    	c = caracte.Next(0, caracter.Length);
	    	l2 = letra.Next(0, letras.Length);
	    	c2 = caracte.Next(0, caracter.Length);
	    	l3 = letra.Next(0, letras.Length);
	    	c3 = caracte.Next(0, caracter.Length);
	    	l4 = letra.Next(0, letras.Length);
	    	c4 = caracte.Next(0, caracter.Length);
	    	l5 = letra.Next(0, letras.Length);
	    	c5 = caracte.Next(0, caracter.Length);
	    	l6 = letra.Next(0, letras.Length);
	    	c6 = caracte.Next(0, caracter.Length);
	    	l7 = caracte.Next(0, caracter.Length);
	    	
	    	senha = caracter[c] + letras[l6] + caracter[c2] + letras[l] + caracter[c3] + letras[l6] + letras[l2] + caracter[c4] + letras[l7] + caracter[c5] + letras[l3] + caracter[c6] + letras[l4] + letras[l5];
			
	    	textBox1.Text = senha;

   			
		}
		void Button2Click(object sender, EventArgs e)
		{
			Clipboard.SetText(textBox1.Text);
		}
	}
}
