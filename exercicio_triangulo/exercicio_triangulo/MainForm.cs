/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 25/03/2025
 * Time: 17:26
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace exercicio_triangulo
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
			float ba, al, re;
			ba = float.Parse (textBox1.Text);
			al = float.Parse (textBox2.Text);
			re = (ba*al)/2;
			textBox3.Text = re.ToString();
		}
		void Button2Click(object sender, EventArgs e)
		{
			float ba, al, re;
			ba = float.Parse (textBox1.Text);
			al = float.Parse (textBox2.Text);
			re = ba*al;
			textBox3.Text = re.ToString();
		}
	}
}
