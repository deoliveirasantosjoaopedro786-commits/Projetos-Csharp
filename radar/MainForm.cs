/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 29/04/2025
 * Time: 20:36
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace radar
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
		
			InitializeComponent();
		
		}
		void Button1Click(object sender, EventArgs e)
		{
			double p1, p2, tempo, vm, resul; 
			p1 = double.Parse(textBox1.Text);
			tempo = double.Parse(textBox2.Text);
			p2 = double.Parse(textBox3.Text);
			vm = (p2- p1)/tempo;
			
			if(vm > 80)
			{
				MessageBox.Show("Munta Aplicada");
			}
			else
			
			{
				MessageBox.Show("Munta Não Aplicada");
			}
			
		}
	}
}
