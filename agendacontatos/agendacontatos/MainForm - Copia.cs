/*
 * Created by SharpDevelop.
 * User: João Pedro
 * Date: 09/12/2025
 * Time: 11:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace agendacontatos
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
			
			richTextBox1.Text += textBox3.Text + '|' + textBox4.Text + '|' + textBox2.Text + '|' +textBox1.Text + '\n'; // nome, endereco, telefone e email
			richTextBox1.SaveFile("agenda.txt", RichTextBoxStreamType.PlainText);
		}
		void Button2Click(object sender, EventArgs e)
		{
			int linha = int.Parse(textBox5.Text);
			try{
				
				for (int i = 0; i < richTextBox1.Lines.Length - 1; i++) {
					
					string[] Info = richTextBox1.Lines[linha -1 ].Split('|');
					
					textBox3.Text = Info[0];
					textBox4.Text = Info[1];
					textBox2.Text = Info[2];
					textBox1.Text = Info[3];
				}
			}
			catch{
				MessageBox.Show("Essa Linha Não Existe");
			}
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			try{
				richTextBox1.LoadFile("agenda.txt", RichTextBoxStreamType.PlainText);
			}
			catch{
				
			}
		}
		void Button3Click(object sender, EventArgs e)
		{	
			
			
			string linha = textBox6.Text;
			
				for (int i = 0; i < richTextBox1.Lines.Length - 1; i++) {
				
					string conteudo = richTextBox1.Lines[i];
					string[] final = conteudo.Split('|');
					if (final[0] == linha) {
						textBox3.Text = final[0];
						textBox4.Text = final[1];
						textBox2.Text = final[2];
						textBox1.Text = final[3];
					}
				}
		}
		
	}
}
