/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 03/06/2025
 * Time: 19:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace netunoesereia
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
		void PictureBox3Click(object sender, EventArgs e)
		{
			double altura, largura, comprimento, volume, pagamento;
			altura = double.Parse(textBox3.Text);
			largura = double.Parse(textBox4.Text);
			comprimento = double.Parse(textBox1.Text);
			volume = altura*largura*comprimento;
			pagamento = volume * 49.99;
			textBox2.Text = (pagamento + 450).ToString("C");
			
			
			
			
		}
		
		
	}
}
