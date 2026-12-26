/*
 * Created by SharpDevelop.
 * User: João Pedro
 * Date: 05/08/2025
 * Time: 21:18
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace bancoetec
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void Button1Click(object sender, EventArgs e)
		{
			string numero = textBox1.Text;
			string soma;
			int n1 = int.Parse(numero[0].ToString());
			int n2 = int.Parse(numero[1].ToString());
			int n3 = int.Parse(numero[2].ToString());
			int n4 = int.Parse(numero[3].ToString());
			int n5 = int.Parse(numero[4].ToString());
			int resul = (n1*1) + (n2*2) + (n3*3) + (n4*4) + (n5*5);
			
			soma = resul.ToString();
			
			textBox2.Text = numero;
			textBox3.Text = soma[0].ToString();
		}
	}
}
