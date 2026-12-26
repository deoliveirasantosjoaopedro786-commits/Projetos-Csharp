using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GerecaoLogin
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
		string[] dados, letra, nacimento;
		string letra1, letra2, nome1, nome2;
		
		void MainFormLoad(object sender, EventArgs e)
		{
			try{
				richTextBox1.LoadFile("usuarios.txt", RichTextBoxStreamType.PlainText);
				richTextBox2.LoadFile("logins.txt", RichTextBoxStreamType.PlainText);
			}catch{
				
			}
		}
		void Button1Click(object sender, EventArgs e)
		{
			string nome = textBox1.Text;
			string nasc = textBox2.Text;
			
			richTextBox1.Text += nome + '|' + nasc + "\n";
			
			richTextBox1.SaveFile("usuarios.txt", RichTextBoxStreamType.PlainText);
			dados = richTextBox1.Text.Split('|');
			//letras inicias senha
				letra1 = nome[0].ToString();
				letra = nome.Split(' ');
				letra2 = letra[2];
				
			//nome 
			nome1 = letra[0].ToLower();
			nome2 = letra[2].ToLower();
			
			//data nacimento
			nacimento = nasc.Split('/');
			
			richTextBox2.Text += nome1 + "." + nome2 + "@etec" + '|' + letra1 + letra2[0] + nacimento[0] + nacimento[2] + "\n";
			richTextBox2.SaveFile("logins.txt", RichTextBoxStreamType.PlainText);
			
		}
		void Button2Click(object sender, EventArgs e)
		{
			int n = int.Parse(textBox4.Text) - 1;
			
			try{
				string linha = richTextBox2.Lines[n];
				string[] senhalogin = linha.Split('|');
				textBox6.Text = senhalogin[0];
				textBox5.Text = senhalogin[1];
			}
			catch
			{
				MessageBox.Show("Essa linha Não existe");
			}
			
			
			
			
		}
		void Button3Click(object sender, EventArgs e)
		{
			textBox6.Clear();
			textBox1.Clear();
			textBox5.Clear();
			textBox4.Clear();
			textBox2.Clear();
		}
		void fortexs(object sender, EventArgs e)
		{
			richTextBox3.Visible = true;
			string linha, nomeletra1, nomeletra2;
			string[] senha, nome;
			
			for (int i = 0; i < richTextBox1.Lines.Length - 1; i++) {
				
					if(richTextBox1.Lines.Length - 1 == richTextBox3.Lines.Length - 1){
					break;
					}
					linha = richTextBox1.Lines[i];
					dados = linha.Split('|');
					senha = dados[1].Split('/');
					nome = dados[0].Split(' ');
					nomeletra1 = nome[0];
					nomeletra2 = nome[2];
					richTextBox3.Text += (nome[0].ToLower() + "." +nome[2].ToLower() + "@etec" +'|' +nomeletra1[0] + nomeletra2[0]+ senha[0] + senha[2] + "\n");
					
				
			}
			
		}
		
	}
}
