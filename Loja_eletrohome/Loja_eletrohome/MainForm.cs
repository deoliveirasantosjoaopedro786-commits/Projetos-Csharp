using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Loja_eletrohome
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		string [] produtos = {"Geladeira", "Televisão", "Celular", "Maquina de Lavar", "Projetor",
							"Notebook", "Mouse", "Teclado", "Pendrive", "Cabo",
							"Videogame", "Controle", "Fone", "Alexa", "Google home",
							"Capa de Celular", "Chaleira Eletrica", "Panela Eletrica", "AirFryer", "Case"};
		
		int [] precosfabrica = {3000, 5000, 2500, 3000, 1500,
						5000, 250, 180, 100, 30,
						3500, 500, 250, 350, 300,
						15, 120, 250, 500, 25};
		
		string [] precovarejo = new string[20];
		
		void Button1Click(object sender, EventArgs e)
		{
			
			for (int i = 0; i < produtos.Length; i++) 
			{
				//calculo
				double lucrolojista = precosfabrica[i] * 0.20;
				double precoComLucro = precosfabrica[i] + lucrolojista;
				double imposto = precoComLucro*0.25;
				double lucroimposto = imposto + precoComLucro;
				
				
				//3 vetor
				precovarejo[i] = lucroimposto.ToString();
				
				
				//imagem tela
				listBox1.Items.Add("Nome: " + produtos[i]);
				listBox1.Items.Add("Preço de Fabrica: " + precosfabrica[i]);
				listBox1.Items.Add("Impostos: " + imposto);
				listBox1.Items.Add("Lucro do Lojista: " + lucrolojista);
				listBox1.Items.Add("Valor de Venda: " + precovarejo[i]);
				
				listBox1.Items.Add("---------------------------------------------------");
				
				
			}
		}
	}
}
