using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace contastelefone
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
		float mediafinal;
		
		void MainFormLoad(object sender, EventArgs e)
		{
			try{
				richTextBox1.LoadFile("funcionarios.txt", RichTextBoxStreamType.PlainText);
			}
			catch{
				
			}
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			richTextBox2.Clear();
			
			string conta = "", maiormedia = "";
			string[] contafuncionarios = {}, funcionarios = {};
			float media = 0;
			
			for (int i = 0; i < richTextBox1.Lines.Length - 1; i++) {
				string linha = richTextBox1.Lines[i];
				funcionarios = linha.Split('|');
				conta += funcionarios[2] + '|';
				contafuncionarios = conta.Split('|');
				
			}
			
			for (int j = 0; j < richTextBox1.Lines.Length - 1; j++) {
				media += float.Parse(contafuncionarios[j]);
				mediafinal = media/(richTextBox1.Lines.Length - 1);
			}
			
			for (int k = 0; k < richTextBox1.Lines.Length - 1; k++) {
				if (mediafinal < float.Parse(contafuncionarios[k])) {
					maiormedia = contafuncionarios[k];
				
					richTextBox2.Text += richTextBox1.Lines[k]+ '\n';
					
				}
						
			}
			richTextBox2.SaveFile("gastões.txt", RichTextBoxStreamType.PlainText);
			label4.Text = "Media: " + (Math.Round(mediafinal, 2).ToString());
		}
		void Button2Click(object sender, EventArgs e)
		{
			richTextBox1.Text += textBox1.Text + '|' + textBox2.Text + '|' + textBox3.Text + '\n';
			richTextBox1.SaveFile("funcionarios.txt", RichTextBoxStreamType.PlainText);
		}
	}
}
