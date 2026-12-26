/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 08/04/2025
 * Time: 18:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PetroOil_LTDA
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		double CA, CB, P1 ,P2 ,P3 ,D ;
		
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void PictureBox2Click(object sender, EventArgs e)
		{
		CA = double.Parse(textBox4.Text);
		CB = double.Parse(textBox5.Text);
		D = (CA-CB)/4;
		P1 = CA-D;
		P2 = P1-D;
		P3 = P2-D;
		textBox1.Text = P1.ToString() + " " + "Km";
		textBox2.Text = P2.ToString() + " " + "Km";
		textBox3.Text = P3.ToString() + " " + "Km";
		}
		void Label2Click(object sender, EventArgs e)
		{
		//vazio//
		}
		
		
	}
}
