/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 06/05/2025
 * Time: 21:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace temperatura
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
			float temperatura = float.Parse(textBox1.Text);
			
			/// Frio Congelante ///
			if (temperatura< 0)
			{
				label2.Text = "Frio Congelante";
				this.BackColor = Color.DeepSkyBlue;
				pictureBox1.Load("Frio.png");
			}
			///Muito Frio///
			else if (temperatura <= 10)
			{
				///resetarlabel//
				label4.Text = "";
				label2.Text = "";
			
				label5.Text = "Muito Frio";
				this.BackColor = Color.SkyBlue;
			}
			///Frio///
			else if (temperatura <= 18)
			{
				///resetarlabel//
				label2.Text = "";
				label5.Text = "";
				
				label4.Text = "Frio";
				this.BackColor = Color.LightSkyBlue;
			}
			///Agradavel///

			else if (temperatura <= 24)
			{
				///resetarlabel//
				label4.Text = "";
				label2.Text = "";
				
				label5.Text = "Agradavél";
				this.BackColor = Color.LightPink;
			}
			///calor///
			else if (temperatura <= 32)
			{
				///resetarlabel//
				label2.Text = "";
				label5.Text = "";
				
				label4.Text = "Calor";
				this.BackColor = Color.LightCoral;
			}
			///muito quente///
			else if (temperatura <= 38)
			{
				///resetarlabel//
				label4.Text = "";
				label2.Text = "";
				
				label5.Text = "Muito Quente";
				this.BackColor = Color.Tomato;
			}
			/// calor escaldante///
			else 
			{
				///resetarlabel//
				label4.Text = "";
				label5.Text = "";
				
				label2.Text = "Calor Escaldante";
				this.BackColor = Color.OrangeRed;
				pictureBox2.Load("Quente.png");
			}
			
			
			 if(temperatura == 909090)
			{
				///resetarlabel//
				label2.Text = "";
				label5.Text = "";
				
				label4.Text = "Resetado";
				this.BackColor = Color.White;
			}
			
				
		}
	
	}
}
