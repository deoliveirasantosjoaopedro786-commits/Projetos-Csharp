using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace conversormoedas
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		
		void conversor (object sender, EventArgs e)
		{
			double valor = double.Parse(textBox1.Text);
 
			if(radioButton1.Checked){
				valor*=5.22;
			}
			if (radioButton2.Checked) {
				valor*=0.0057;
			}
			if (radioButton3.Checked) {
				valor*=6.17;
			}
			
			textBox2.Text = valor.ToString();
			
		}
	}
}
