/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 22/04/2025
 * Time: 21:03
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace micangas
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
		void Label8Click(object sender, EventArgs e)
		{
			double colar1, colar2, colar3, feixe = 2.40 ,
			qtedini1, qtedini2, qtedini3, qtedfi1, qtedfi2, qtedfi3, calculovendido1, calculovendido2, calculovendido3, calculogastado1, 
			calculogastado2, calculogastado3, calculoliquido1, calculoliquido2, calculoliquido3;
			
			
			
			
			
			
			
			// qted inicial
			qtedini1 = double.Parse (txqtedinicial1.Text);
			qtedini2 = double.Parse (txqtedinicial2.Text);
			qtedini3 = double.Parse (txqtedinicial3.Text);
			
			// qted final
			qtedfi1 = double.Parse (txqtedfinal1.Text);
			qtedfi2 = double.Parse (txqtedfinal2.Text);
			qtedfi3 = double.Parse (txqtedfinal3.Text);
			
			// custo dos colares
			colar1 = (0.15*15) + feixe;
			colar2 = (0.15*20) + feixe;
			colar3 = (0.15*35) + feixe;
			
			
			// calculo vendido
			calculovendido1 = qtedini1 - qtedfi1;
			calculovendido2 = qtedini2 - qtedfi2;
			calculovendido3 = qtedini3 - qtedfi3;
			
			// calculo gasto
			calculogastado1 = colar1*calculovendido1;
			calculogastado2 = colar2*calculovendido2;
			calculogastado3 = colar3*calculovendido3;
			
			// calculo liquido
			calculoliquido1 = (18*calculovendido1) - calculogastado1;
			calculoliquido2 = (25*calculovendido2) - calculogastado2;
			calculoliquido3 = (32*calculovendido3) - calculogastado3;	
				
			
			txqtedvendido1.Text = calculovendido1.ToString();
			txqtedvendido2.Text = calculovendido3.ToString();
			txqtedvendido3.Text = calculovendido3.ToString();
			
			txvalorgasto1.Text = calculogastado1.ToString("C");
			txvalorgasto2.Text = calculogastado2.ToString("C");
			txvalorgasto3.Text = calculogastado3.ToString("C");
			
			// valor bruto //
			txvalorbruto1.Text = (18*calculovendido1).ToString("C");
			txvalorbruto2.Text = (25*calculovendido2).ToString("C");
			txvalorbruto3.Text = (32*calculovendido3).ToString("C");
			
			// valor liquido //
			txvalorliquido1.Text = calculoliquido1.ToString("C");
			txvalorliquido2.Text = calculoliquido2.ToString("C");
			txvalorliquido3.Text = calculoliquido3.ToString("C");
			
			// ------ relatorio final ------ //
			
			
			// gastos //
			txtotalgasto.Text = (calculogastado1 + calculogastado2 + calculogastado3).ToString("C");
			
			// valor bruto // 
			txvalortotalbruto.Text = (calculovendido1 + calculovendido2 + calculovendido3).ToString("C");
			
			// valor liquido //
			txvalortotalliquido.Text = (calculoliquido1 + calculoliquido2 + calculoliquido3).ToString("C");
		}
		
	
		
	}
}
