/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 13/05/2025
 * Time: 19:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace xuxa_era_uma_vez
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		double adulto, gravida, filhote, calculo, calculo2, quantidade, estoque, estoque2;
		
		public MainForm()
		{
			
			InitializeComponent();
		
		}
	
		void Button2Click(object sender, EventArgs e)
		{
			quantidade = double.Parse(textBox1.Text);
			adulto = quantidade*1000;
				///calculo de porcentagem///
			calculo = (7*adulto)/100;
				//calculo de desconto/// 
			calculo2 = (adulto-calculo);
			estoque = 11500 - quantidade;
			textBox4.Text = estoque.ToString();
			
			
			if(quantidade >= 7)
			
			textBox2.Text = calculo2.ToString("C");
			
			else
			textBox2.Text = adulto.ToString("C");
			
			if(quantidade > 11500)
			textBox4.Text = "estoque indisponivel".ToString();
			

			
			    
			    
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			quantidade = double.Parse(textBox1.Text);
			gravida = quantidade*1500;
			textBox3.Text = gravida.ToString("C");
			estoque = 500 - quantidade;
			textBox3.Text = estoque.ToString();
			
			if(quantidade > 500)
			textBox3.Text = "estoque indisponivel".ToString();
	
			
		}
		
		void Button3Click(object sender, EventArgs e)
		{
			quantidade = double.Parse(textBox1.Text);
			filhote = quantidade*1000;
				///calculo de porcentagem///
			calculo = (7*filhote)/100;
				//calculo de desconto/// 
			calculo2 = (filhote -calculo);
			estoque = 7000 - quantidade;
			textBox5.Text = estoque.ToString();
			
			
			if(quantidade >= 14)
			
			textBox2.Text = calculo2.ToString("C");
			
			else 
				textBox2.Text = filhote.ToString("C");
			
			if(quantidade > 7000)
			textBox5.Text = "estoque indisponivel".ToString();
		}
		
		
		
		
	}
}
