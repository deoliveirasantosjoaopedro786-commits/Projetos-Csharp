/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 03/06/2025
 * Time: 21:40
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace netuno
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
			double altura, largura, comprimento, volume, pagamento, imposto, adicional=0;
			
			////recebimento de dados////
			altura = double.Parse(textBox1.Text);
			largura = double.Parse(textBox2.Text);
			comprimento = double.Parse(textBox3.Text);
			
			volume = altura*largura*comprimento;
			pagamento = volume * 57.99;
			
			
			
			if(volume > 250)
			{
				adicional = (pagamento*60)/100;
				
				pictureBox1.Load("cheio.png");
			}
			else if(volume > 100)	
			{
				adicional = (pagamento*40)/100;
				pictureBox1.Load("media.png");
			}
			else if(volume > 50)
			{
				adicional = (pagamento*20)/100;
				pictureBox1.Load("pequena.png");
			}
			
			imposto = ((450+pagamento + adicional)*22)/100;
			
			////valor volume////
			textBox4.Text = volume.ToString();
			
			////valor do serviço////
			textBox5.Text = pagamento.ToString("C");
			
			////valor adicinal////
			textBox10.Text = adicional.ToString("C");
			
			////taxa fixa////
			textBox6.Text = (450).ToString("C");
			
			////valor antes dos impostos////
			textBox7.Text = (adicional + pagamento + 450).ToString("C");
			
			///valor dos impostos///
			textBox8.Text = imposto.ToString("C");
			
			///valor total///
			textBox9.Text = (adicional + pagamento + 450 + imposto).ToString("C");
		}
		
		
		
	}
}
