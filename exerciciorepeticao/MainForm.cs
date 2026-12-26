/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 10/06/2025
 * Time: 21:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace exerciciorepeticao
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
			
			
			listBox1.Items.Add(1);
			listBox1.Items.Add(2);
			listBox1.Items.Add(3);
			listBox1.Items.Add(4);
			listBox1.Items.Add(5);
			listBox1.Items.Add(6);
			listBox1.Items.Add(7);
			listBox1.Items.Add(8);
			listBox1.Items.Add(9);
			listBox1.Items.Add(10);
		
		}
		void Button2Click(object sender, EventArgs e)
		{
			int N = int.Parse(textBox1.Text);
			for(int i=1; i<=10; i++)
			{
				listBox1.Items.Add(N + " X "+ i + " = "+ i*N);
				
			}
			
			
		}
	}
}
