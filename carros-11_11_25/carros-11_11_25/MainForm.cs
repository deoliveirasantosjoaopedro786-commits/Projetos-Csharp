using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace carros_11_11_25
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		string placas, maiorkm;
		float mediafinal;
		void Button2Click(object sender, EventArgs e)
		{
			//mostrar lista
			richTextBox2.Clear();
			richTextBox1.LoadFile("carros.txt", RichTextBoxStreamType.PlainText);
			string[] carros = richTextBox1.Text.Split('\n');
			string[] carrosfinal;
			float media = 0;
			
			for (int i = 0; i < carros.Length; i++) {
				string carro = carros[i];
				carrosfinal = carro.Split('#');
				
				for (int j = 0; j < carrosfinal.Length - 1; j++) {
					float contakm = float.Parse(carrosfinal[j + 1]);
					media = (contakm/40) + media;
					maiorkm += (contakm/40).ToString() + '|';
					richTextBox2.Text += '\n' +"Placa do Veiculo: " + carrosfinal[j] + '\n' + "Km/L: " +(contakm/40) + '\n' + "______________________________" + '\n';
					
					placas += carrosfinal[j] + '|';
				}
				
				
			}
			
			mediafinal = (media/15);
			richTextBox2.Text += "Media de Consumo: " + Math.Round(mediafinal, 2);
			
		}
		void Button1Click(object sender, EventArgs e)
		{
			//melhores
			richTextBox2.Clear();
			try{
				string[] placa = placas.Split('|');
				string[] melhores = maiorkm.Split('|');
				
				for (int i = 0; i < placa.Length -1; i++) {
					if(mediafinal < float.Parse(melhores[i])){
						richTextBox2.Text += placa[i] + '\n';
						
					}
						
				}
				MessageBox.Show("Seu Arquivo foi Criado com Exito");
				richTextBox2.SaveFile("melhores.txt", RichTextBoxStreamType.PlainText);
					
			}catch{
				
			}
		}
	}
}
