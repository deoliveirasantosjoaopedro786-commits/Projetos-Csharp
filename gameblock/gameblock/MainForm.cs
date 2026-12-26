using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace gameblock
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		
		int numero, vida1, dano2, defesa3;
		int vida = 120;
			int dano = 20;
			int defesa = 50;
		Random random = new Random();
		
		
		void Panel1Paint(object sender, PaintEventArgs e)
		{
//			if(numero == 0)
//			{
//				this.panel1.BackColor = Color.Red;
//			}
//			if(numero < 10)
//			{
//				this.panel1.BackColor = Color.Yellow;
//			}
//			if(numero > 15)
//			{
//				this.panel1.BackColor = Color.Orange;
//			}
//			if(numero == 20)
//			{
//				this.panel1.BackColor = Color.Green;
//			}
//			
//			
		
		}
		Random aleatorio = new Random();
		void Button1Click(object sender, EventArgs e)
		{
			
			numero = random.Next(1, 21);
			
			vida1 = aleatorio.Next(115, 136);
			dano2 = aleatorio.Next(15, 31);
			defesa3 = aleatorio.Next(40, 56);
			
			button1.Text = numero.ToString();
			
			
			
			if(numero == 1)
			{
				this.panel1.BackColor = Color.DarkRed;
				vida  = 80;
				dano = 10;
				defesa = 30;
			}
			else if(numero <= 10)
			{
				this.panel1.BackColor = Color.Red;
				vida  = 110;
				dano = 15;
				defesa = 60;
			}
			else if(numero <= 15)
			{
				this.panel1.BackColor = Color.Yellow;
				vida  = vida1;
				dano = dano2;
				defesa = defesa3;
			}
			else if(numero <= 19)
			{
				this.panel1.BackColor = Color.Green;
				vida  = 150;
				dano = 30;
				defesa = 90;
			}
			else if(numero == 20)
			{
				this.panel1.BackColor = Color.DarkGreen;
				vida  = 240;
				dano = 40;
				defesa = 100;
			}
			
			label1.Text = vida.ToString();
			label2.Text = dano.ToString();
			label3.Text = defesa.ToString();
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			label1.Text = vida.ToString();
			label2.Text = dano.ToString();
			label3.Text = defesa.ToString();
		}
	}
}
