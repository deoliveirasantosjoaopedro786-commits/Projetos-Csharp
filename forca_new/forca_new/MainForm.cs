using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace forca_new
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		string palavra, conta;
		int erro = 0;
		
		
		void Button26Click(object sender, EventArgs e)
		{
			palavra = textBox1.Text;
			 conta = "";
			 
			
			for(int i = 0; i<palavra.Length; i++)
			{
				conta += "?";
				
			}
			label1.Text = conta;
			button26.Visible = false;
			textBox1.Visible = false;
		}
		
		void Button7Click(object sender, EventArgs e)
		{
			Application.Restart();
		
		}
		void Panel1Paint(object sender, PaintEventArgs e)
		{
		}
		void AClick(object sender, EventArgs e)
		{
			Button bt = sender as Button;
			
			string vazio = "";
			bool acertou = false;
			for(int i = 0; i < palavra.Length; i++)
			{
				if(palavra[i].ToString() == bt.Text)
				{
					vazio += bt.Text;
					bt.BackColor = Color.Green;
					acertou = true;
				}
				else
				{
					vazio += conta[i];
				}
				
			}
			if(!acertou)
			{
				bt.BackColor = Color.Red;
				erro++;
			}
			
			if(erro > 7)
			{
				Application.Restart();
			}
			
			
			conta = vazio;
			label1.Text = conta;
			label2.Text = "Erro: " + erro;
			if(conta == palavra)
			{
				MessageBox.Show("Você Acertou");
			}
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
		void Button27Click(object sender, EventArgs e)
		{
			
			
		}
		
	}
}
