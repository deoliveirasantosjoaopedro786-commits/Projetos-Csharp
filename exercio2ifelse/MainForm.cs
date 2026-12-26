/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 01/05/2025
 * Time: 01:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace exercio2ifelse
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
		void PictureBox1Click(object sender, EventArgs e)
		{
			double p1 = double.Parse(textBox1.Text);
			double p2 = double.Parse(textBox2.Text);
			double tempo = double.Parse(textBox3.Text);
			double vm = (p2 - p1) / tempo;
				
			if(vm > 80)
				{
				label2.Text = ("Multa Aplicada");
				}
			else
			{
				label2.Text = ("Multa Não foi Aplicada");
			}
			
			label1.Text = "Velocidade Media: " + vm.ToString();
			
		}
		
		
	}
}
