/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 10/06/2025
 * Time: 02:29
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Irmaosaobra3._
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		double metro, calculo=0, peso=0,  espessura=0, quantidade=0, preço=0, tipob=0, tamanho;
		
		public MainForm()
		{
	
			InitializeComponent();
			
		}
		void Button1Click(object sender, EventArgs e)
		{
			string Piso_Ceramica = boxPiso.SelectedItem.ToString();
			string Piso_Porcelanato = boxPiso.SelectedItem.ToString();
			string Piso_laminado = boxPiso.SelectedItem.ToString();
			string Piso_vinilico = boxPiso.SelectedItem.ToString();
			string Piso_emborrachado = boxPiso.SelectedItem.ToString();
			metro = double.Parse(textBox1.Text);
			
			//Tipos de Piso Porcelanato//
			switch(Piso_Porcelanato)
			{
						case"Porcelanato Marmorizado Acetinado - 9mm":
						tamanho = 0.90*0.90;
						peso = metro*17.27;
						preço = quantidade*73.02; 
						break;
						
						case"Porcelanato Marmorizado Polido - 9mm":
						tamanho = 0.90*0.90;
						peso = metro*19;
						preço = quantidade*97.12;
						break;
			}
			
			//Tipos de Piso Ceramica//
			switch(Piso_Ceramica)
			{
						case"Piso Cerâmico Marmorizado Acetinado - 8mm":
						tamanho = 0.81*0.81;
						peso = metro*17; //metro*peso medio m2
						preço = quantidade*39.90; //preço por peça
						break;
						
						case"Piso Cerâmico Cimentício Acetinado - 7,9 mm":
						tamanho = 0.58*0.58;
						peso = metro*14.25;
						preço = quantidade*22.67; 
						break;
						
						case"Piso Cerâmico Amadeirado Acetinado - 8,6mm":
						tamanho = 0.27*0.110;
						peso = metro*18.5;
						preço = quantidade*32.81;
						break;
						
						case"Piso Cerâmico Decorado Acetinado - 7,50mm":
						tamanho = 0.46*0.46;
						peso = metro*13;
						preço = quantidade*5.15; 
						break;
					
			}
			switch(Piso_laminado)
			{
						case"Piso Laminado Click Legno - 7mm":
						tamanho = 1.36*0.217;
						peso = metro*5.8;
						preço = quantidade*18.58; 
						break;
						
						case"Piso Laminado Prime Cappuccino - 7mm":
						tamanho = 1.36*0.197;
						peso = metro*5.7;
						preço = quantidade*16.84; 
						break;
						
						case"Piso Laminado Click Elmo Ravena - 7mm":
						tamanho = 0.136*0.217;
						peso = metro*5.8;
						preço = quantidade*18.58; 
						break;
						
						case"Piso Laminado Click Affara Chocolate - 7mm":
						tamanho = 0.1357*0.25;
						peso = metro*6;
						preço = quantidade*15.58; 
						break;
						
			}
			switch(Piso_vinilico)
			{
						case"Piso Vinílico Autocolante Cimento Queimado - 1,50mm":
						tamanho = 0.304*0.609;
						peso = metro*1.30;
						preço = quantidade*7.47; 
						break;
						
						case"Piso Vinílico Cola Carvalho Madeira - 2,00mm":
						tamanho = 0.19*0.130;
						peso = metro*3.6;
						preço = quantidade*17.57;
						break;
						
						case"Piso Vinílico Autocolante Amadeirado off White - 2,00mm":
						tamanho = 0.152*0.91;
						peso = metro*3.3;
						preço = quantidade*6.09;
						break;
			}
			switch (Piso_emborrachado)
			{
					case"Piso de Borracha Estriado - 4,00mm":
					tamanho = 0.50*0.50;
					peso = metro*3.7;
					preço = quantidade*34.90;
					break;
					case"Piso de Borracha Academia Preto - 11,00mm":
					tamanho = 0.50*0.50;
					peso = metro*22;
					preço = quantidade*52.90;
					break;
			}
				
				
				quantidade = (metro/tamanho);
				textBox2.Text = (preço - tipob).ToString("C");
				textBox3.Text = peso.ToString("N2") + " kg";
				textBox5.Text = Math.Ceiling(quantidade).ToString();
				textBox4.Text = Math.Ceiling((metro/tamanho)*1.10).ToString();
				
				// Math.Ceiling - serve para arrendondar o numero //
		}
	
		
		void BoxMaterialSelectedIndexChanged(object sender, EventArgs e)
		{
			string Material = BoxMaterial.SelectedItem.ToString();
			pictureBox1.Load("processan.png");
			pictureBox2.Load("processando.png");
			boxPiso.Items.Clear();
			//Material de Piso
			if(Material == "Porcelanato")
			{
				boxPiso.Items.Add("Porcelanato Marmorizado Acetinado - 9mm");
				boxPiso.Items.Add("Porcelanato Marmorizado Polido - 9mm");
			}
			
			else if(Material == "Ceramica")
			{
				boxPiso.Items.Add("Piso Cerâmico Marmorizado Acetinado - 8mm");
				boxPiso.Items.Add("Piso Cerâmico Cimentício Acetinado - 7,9 mm");
				boxPiso.Items.Add("Piso Cerâmico Amadeirado Acetinado - 8,6mm");
				boxPiso.Items.Add("Piso Cerâmico Decorado Acetinado - 7,50mm");
			}
			
			else if (Material == "Laminado") 
			{
				boxPiso.Items.Add("Piso Laminado Click Legno - 7mm");
				boxPiso.Items.Add("Piso Laminado Prime Cappuccino - 7mm");
				boxPiso.Items.Add("Piso Laminado Click Elmo Ravena - 7mm");
				boxPiso.Items.Add("Piso Laminado Click Affara Chocolate - 7mm");
			}
			else if (Material == "Vinilico") 
			{
				boxPiso.Items.Add("Piso Vinílico Autocolante Cimento Queimado - 1,50mm");
				boxPiso.Items.Add("Piso Vinílico Cola Carvalho Madeira - 2,00mm");
				boxPiso.Items.Add("Piso Vinílico Autocolante Amadeirado off White - 2,00mm");
			}
			else if (Material == "Piso para piscina (antiderrapante)") 
			{
				boxPiso.Items.Add("");
			}
			else if (Material == "Piso para área interna") 
			{
				boxPiso.Items.Add("");
			}
			else if (Material == "Emborrachado")
			{
				boxPiso.Items.Add("Piso de Borracha Estriado - 4,00mm");
				boxPiso.Items.Add("Piso de Borracha Academia Preto - 11,00mm");
			}
			else if (Material == "Pisos de pedra") 
			{
				boxPiso.Items.Add("");
			}
		}
		
		void ComboBox2SelectedIndexChanged(object sender, EventArgs e)
		{
			string Tipo = comboBox2.SelectedItem.ToString();
			if(Tipo == "B")
			{
				tipob = preço*0.30; //desconto de tipo, tipo B e inferior e mas barato, tipo A melhor so que mas caro
			}
			else if(Tipo == "A")
			{
				tipob = preço*0;
			}
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			
			textBox6.SelectedText = "60x60";
			MessageBox.Show("Isso Tudo e so uma Media de Valores, não leve como valor final");
		}
		void BoxPisoSelectedIndexChanged(object sender, EventArgs e)
		{
			string Piso_Ceramica = boxPiso.SelectedItem.ToString();
			string Piso_Porcelanato = boxPiso.SelectedItem.ToString();
			string Piso_laminado = boxPiso.SelectedItem.ToString();
			string Piso_vinilico = boxPiso.SelectedItem.ToString();
			string Piso_emborrachado = boxPiso.SelectedItem.ToString();
			textBox6.Clear();
			switch(Piso_laminado)
			{
					case"Piso Laminado Click Legno - 7mm":
					pictureBox1.Load("piso/piso_laminado.jpg");
					pictureBox2.Load("piso/piso_laminado_c.jpg");
					textBox6.SelectedText = "136x21,7";
					break;
					case"Piso Laminado Prime Cappuccino - 7mm":
					pictureBox1.Load("piso/piso_laminado_prime_capp.jpg");
					pictureBox2.Load("piso/piso_laminado_prime_cappu.jpg");
					textBox6.SelectedText = "136x19,7";
					break;
					case"Piso Laminado Click Elmo Ravena - 7mm":
					pictureBox1.Load("piso/piso_lm.jpg");
					pictureBox2.Load("piso/piso_lc.jpg");
					textBox6.SelectedText = "136x21,7";
					break;
					case"Piso Laminado Click Affara Chocolate - 7mm":
					pictureBox1.Load("piso/piso_lma.jpg");
					pictureBox2.Load("piso/piso_lca.jpg");
					textBox6.SelectedText = "136x21,7";
					break;
			}
			switch(Piso_Porcelanato)
			{
					case"Porcelanato Marmorizado Acetinado - 9mm":
					pictureBox1.Load("piso/pm.jpg");
					pictureBox2.Load("piso/porcelanato_marmorizado.jpg");
					textBox6.SelectedText = "90x90";
					break;
					
					case"Porcelanato Marmorizado Polido - 9mm":
					pictureBox1.Load("piso/polido.jpg");
					pictureBox2.Load("piso/porcelanato_.jpg");
					textBox6.SelectedText = "90x90";
					break;
			}
			switch(Piso_Ceramica)
			{
					case"Piso Cerâmico Marmorizado Acetinado - 8mm":
					pictureBox1.Load("piso/piso_ceramico_marmorizado_acetinado.jpg");
					pictureBox2.Load("piso/piso_ceramico_marmorizado_acetinado_casa.jpg");
					textBox6.SelectedText = "81x81";
					break;
					
					case"Piso Cerâmico Cimentício Acetinado - 7,9 mm":
					pictureBox1.Load("piso/piso_cimentado.jpg");
					pictureBox2.Load("piso/piso_ceramico_cimentado_casa.jpg");
					textBox6.SelectedText = "58x58";
					break;
					
					case"Piso Cerâmico Amadeirado Acetinado - 8,6mm":
					pictureBox1.Load("piso/piso_cm.jpg");
					pictureBox2.Load("piso/piso_cm_c.jpg");
					textBox6.SelectedText = "27x110";
					break;
					
					case"Piso Cerâmico Decorado Acetinado - 7,50mm":
					pictureBox1.Load("piso/piso_mm.jpeg");
					pictureBox2.Load("piso/piso_mmc.jpeg");
					textBox6.SelectedText = "46x46";
					break;
			}
			switch(Piso_vinilico)
			{
					case"Piso Vinílico Autocolante Cimento Queimado - 1,50mm":
					pictureBox1.Load("piso/piso_vinilico.jpg");
					pictureBox2.Load("piso/piso_vinilico_.jpg");
					textBox6.SelectedText = "30,4x60,9";
					break;
					
					case"Piso Vinílico Cola Carvalho Madeira - 2,00mm":
					pictureBox1.Load("piso/piso_m.jpg");
					pictureBox2.Load("piso/piso_mc.jpg");
					textBox6.SelectedText = "19x130";
					break;
					
					case"Piso Vinílico Autocolante Amadeirado off White - 2,00mm":
					pictureBox1.Load("piso/piso_vm.jpg");
					pictureBox2.Load("piso/piso_vmc.jpg");
					textBox6.SelectedText = "15.2X91";
					break;
			}
			switch(Piso_emborrachado)
			{
				case"Piso de Borracha Estriado - 4,00mm":
				pictureBox2.Load("piso/piso_bc.jpeg");
				pictureBox1.Load("piso/piso_b.jpeg");
				textBox6.SelectedText = "50x50";
				break;
				case"Piso de Borracha Academia Preto - 11,00mm":
				pictureBox2.Load("piso/piso_ba.jpg");
				pictureBox1.Load("piso/piso_bp.jpg");
				textBox6.SelectedText = "50x50";
				break;
			}
			
			
		}
		void LinkLabel1LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			System.Diagnostics.Process.Start("https://google.com"); //colocar link do github do site
		}
		void LinkLabel2LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string link = "https://gogle.com";
			string Video = boxPiso.SelectedItem.ToString();
			if(Video == "Porcelanato Marmorizado Acetinado - 9mm" ) // 1
			{
				link = "https://youtu.be/P9WeQzvBqZ8?si=ZzTgZo89eOn470oc";
			}
			else if (Video == "Porcelanato Marmorizado Polido - 9mm" ) //2
			{
				link = "https://youtu.be/_BvzHp7Alt4?si=y5ZIxlErVV_V9USp";
			}
			else if (Video == "Piso Laminado Click Legno - 7mm" ) //3
			{
				link = "https://youtu.be/1BmcsoaCpZU?si=BQXluMyy0oTV3rOx";
			}
			else if (Video == "Piso Cerâmico Cimentício Acetinado - 7,9 mm" ) //4
			{
				link = "https://youtube.com/shorts/wbVnSbkChPY?si=s5R0Zq3NDyMZaG1B";
			}
			else if (Video == "Piso Cerâmico Marmorizado Acetinado - 8mm" ) //5
			{
				link = "https://youtube.com/shorts/-cmhtNGi8_I?si=wJd1Q7PK374LyTY4";
			}
			else if (Video == "Piso Laminado Prime Cappuccino - 7mm" ) //6
			{
				link = "https://youtu.be/RQhl3rqQqUA?si=YpPmPfE6m8LZ3w9Z";
			}
			else if (Video == "Piso Cerâmico Amadeirado Acetinado - 8,6mm")
			{
				link = "https://youtu.be/RbrAqs7QCRI?si=lEUDQYw66pGbdK48";
			}
			else if (Video == "Piso Vinílico Autocolante Cimento Queimado - 1,50mm")
			{
				link= "https://youtu.be/c4-GaUIaPYU?si=NgAUBO_peS8uzgNd";
			}
			else if (Video == "Piso Vinílico Cola Carvalho Madeira - 2,00mm")
			{
				link= "https://youtu.be/EYcLZ7UlYig?si=JnmQLXgMaUHS1lhm";
			}
			else if (Video == "Piso de Borracha Estriado - 4,00mm")
			{
				link= "https://youtu.be/DsK0hw7_54o?si=80IYuwUdOm8yo4SQ";
			}
			else if (Video == "Piso Cerâmico Decorado Acetinado - 7,50mm")
			{
				link="https://youtu.be/p_iWgk_IXAs?si=kng_8aGOf_Z7Rlj4";
			}
			else if (Video =="Piso Vinílico Autocolante Amadeirado off White - 2,00mm")
			{
				link="https://youtu.be/c4-GaUIaPYU?si=NgAUBO_peS8uzgNd";
			}
			else if (Video =="Piso Laminado Click Elmo Ravena - 7mm")
			{
				link="https://youtu.be/88bCVletZ2U?si=O3WoEiabQic-kyio";
			}
			else if (Video =="Piso Laminado Click Affara Chocolate - 7mm")
			{
				link="https://youtu.be/88bCVletZ2U?si=O3WoEiabQic-kyio";
			}
			else if (Video =="Piso de Borracha Academia Preto - 11,00mm")
			{
				link="https://youtu.be/qRGBa5WBSJs?si=sOmN2OANv_T39zca";
			}
			System.Diagnostics.Process.Start(link);
		}
		void LinkLabel3LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string link = "https://gogle.com";
			string compra = boxPiso.SelectedItem.ToString();
			if(compra == "Porcelanato Marmorizado Acetinado - 9mm" ) // 1
			{
				link = "https://www.leroymerlin.com.br/porcelanato-marmorizado-acetinado-borda-reta-interno-90x90cm-onix-satin-biancogres_90820184";
			}
			else if (compra == "Porcelanato Marmorizado Polido - 9mm" ) //2
			{
				link = "https://www.leroymerlin.com.br/porcelanato-marmorizado-polido-borda-reta-interno-90x90cm-calacata-oro-lux-biancogres_90820191";
			}
			else if (compra == "Piso Laminado Click Legno - 7mm" ) //3
			{
				link = "https://www.leroymerlin.com.br/piso-laminado-click-legno-blanche-136x21,7cm-m2-artens_89238121";
			}
			else if (compra == "Piso Cerâmico Cimentício Acetinado - 7,9 mm" ) //4
			{
				link = "https://www.leroymerlin.com.br/piso-ceramico-cimenticio-acetinado-borda-reta-interno-66x66cm-cortona-formigres_92302714";
			}
			else if (compra == "Piso Cerâmico Marmorizado Acetinado - 8mm" ) //5
			{
				link = "https://www.leroymerlin.com.br/piso-ceramico-marmorizado-acetinado-borda-reta-interno-81x81cm-selene-grey-formigres-prime_92343524";
			}
			else if (compra == "Piso Laminado Prime Cappuccino - 7mm" ) //6
			{
				link = "https://www.leroymerlin.com.br/piso-laminado-prime-cappuccino-136x19,7cm-m2-eucafloor_87744965";
			}
			else if (compra == "Piso Cerâmico Amadeirado Acetinado - 8,6mm")
			{
				link = "https://www.leroymerlin.com.br/piso-ceramico-amadeirado-acetinado-borda-reta-externo-27x110cm-phd27500r-incefra_92222291";
			}
			else if (compra == "Piso Vinílico Autocolante Cimento Queimado - 1,50mm")
			{
				link= "https://www.leroymerlin.com.br/piso-vinilico-autocolante-medio-industry-cimento-queimado-cinza-m2-artens_90394773";
			}
			else if (compra == "Piso Vinílico Cola Carvalho Madeira - 2,00mm")
			{
				link= "https://www.leroymerlin.com.br/piso-vinilico-cola-carvalho-madeira-marrom-m2-verona_92156883";
			}
			else if (compra == "Piso de Borracha Estriado - 4,00mm")
			{
				link= "https://www.leroymerlin.com.br/piso-de-borracha-estriado-preto-50x50cm-daud_92108044";
			}
			else if (compra == "Piso Cerâmico Decorado Acetinado - 7,50mm")
			{
				link="https://www.leroymerlin.com.br/piso-ceramico-decorado-acetinado-borda-arredondada-externo-46x46cm-vpc-46504-viva-ceramica_91996856";
			}
			else if (compra =="Piso Vinílico Autocolante Amadeirado off White - 2,00mm")
			{
				link="https://www.leroymerlin.com.br/piso-vinilico-autocolante-amadeirado-regua-m2-off-white-tubrax_1570771319?referrer=category-page";
			}
			else if (compra =="Piso Laminado Click Elmo Ravena - 7mm")
			{
				link="https://www.leroymerlin.com.br/piso-laminado-click-elmo-ravena-136x21,7cm-m2-artens_89238114";
			}
			else if (compra =="Piso Laminado Click Affara Chocolate - 7mm")
			{
				link="https://www.leroymerlin.com.br/piso-laminado-click-affara-chocolate-25x135,7cm-m2-adoro_92158451?referrer=category-page";
			}
			else if (compra =="Piso de Borracha Academia Preto - 11,00mm")
			{
				link="https://www.leroymerlin.com.br/piso-de-borracha-academia-preto-50x50cmx11mm-monocolor-peca-aubicon_92234975";
			}
			
			System.Diagnostics.Process.Start(link);
		}
	
	}
}
