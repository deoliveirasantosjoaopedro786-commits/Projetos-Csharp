/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 20/05/2025
 * Time: 18:42
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace calculodesalario2._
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
			double inss, irrf, salario;
			
			salario = double.Parse(textBox4.Text);
			
			
			//irrf (imposto de renda)//
			
			if (salario < 3500)
			{ 
				textBox2.Text = "Isento".ToString();
				textBox3.Text = salario.ToString("C");
			}
			else if (salario <= 7000)
			{
				irrf = (10*salario)/100;
				textBox2.Text = irrf.ToString("C");
				textBox3.Text = (salario - irrf).ToString("C");
			}
			else if (salario <= 12000)
			{
				
				irrf = (15*salario)/100;
				textBox2.Text = irrf.ToString("C");
				textBox3.Text = (salario - irrf).ToString("C");
			}
			else if (salario <= 20000)
			{
				
				irrf = (20*salario)/100;
				textBox2.Text = irrf.ToString("C");
				textBox3.Text = (salario - irrf).ToString("C");
			} 
			else
			{
				
				irrf = (25*salario)/100;
				textBox2.Text = irrf.ToString("C");
				textBox3.Text = (salario - irrf).ToString("C");
			} 
			
				
		
		}
		
	}	
}
