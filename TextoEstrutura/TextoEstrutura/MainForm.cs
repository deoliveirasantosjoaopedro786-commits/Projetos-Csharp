/*
 * Criado por SharpDevelop.
 * Usuário: João Pedro
 * Data: 21/10/2025
 * Hora: 18:59
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TextoEstrutura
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
		
		string[] dados;
		void buttonguardar(object sender, EventArgs e)
		{
			string nome = textBox1.Text;
			string cpf = textBox2.Text;
			int idade = int.Parse(textBox3.Text);
			
			richTextBox1.Text += nome + "|" + cpf +"|" + idade + "\n";
			richTextBox1.SaveFile("agend.text", RichTextBoxStreamType.PlainText);
			textBox1.Clear();
			textBox2.Clear();
			textBox3.Clear();
			
		}
		
		void clear(object sender, EventArgs e)
		{
			textBox1.Clear();
			textBox2.Clear();
			textBox3.Clear();
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			try{
			richTextBox1.LoadFile("agend.text", RichTextBoxStreamType.PlainText);
			
			}catch{
				
			}
		}
		void Consulta(object sender, EventArgs e)
		{
			int n = int.Parse(textBox4.Text);
			try{
				string linha = richTextBox1.Lines[n];
				dados = linha.Split('|');
				textBox1.Text = dados[0];
				textBox2.Text = dados[1];
				textBox3.Text = dados[2];
			}catch{
				
			}
		}
		void pesquisar(object sender, EventArgs e)
		{
			
			bool achou = false;
			string nome = textBox1.Text;
			for (int i = 0; i < (richTextBox1.Lines.Length - 1); i++) {
				if(nome == dados[0]){
					textBox1.Text = dados[0];
					textBox2.Text = dados[1];
					textBox3.Text = dados[2];
					achou = true;
				}
			}
			if(!achou)
			{
				
			}
		}
	}
	
}
