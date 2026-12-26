/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 01/04/2025
 * Time: 21:11
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace luxlumine2._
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
    	void  ListBox1SelectedIndexChanged(object sender, EventArgs e)
{
		    double mt, qu, peso = 0, val = 0;
		    mt = 7;
		
		    // Verifica se o usuário digitou a metragem corretamente
		    
		
		    qu = mt / 0.36; // Assume 60x60 como padrão
		    string piso = listBox1.SelectedItem.ToString();
		
		    switch (piso)
		    {
		        case "Granito":
		            peso = qu * 8;
		            val = mt * 60;
		            break;
		        case "Porcelana":
		            peso = qu * 5.5;
		            val = mt * 94.99;
		            break;
		        case "Vinílico de Madeira":
		            peso = qu * 7;
		            val = mt * 40;
		            break;
		        case "Silestone":
		            peso = qu * 55;
		            val = mt * 800;
		            break;
		        case "Nanoglass":
		            peso = qu * 55;
		            val = mt * 675;
		            break;
		        case "Mármore":
		            peso = qu * 70;
		            val = mt * 340;
		            break;
		        case "Granilite":
		            peso = qu * 75;
		            val = mt * 575;
		            break;
		        case "Epóxi":
		        case "Cerâmica":
		            peso = qu * 1.75;
		            val = mt * 65;
		            break;
		        case "Cimento Queimado":
		            peso = qu * 25;
		            val = mt * 37.5;
		            break;
		    }
		
		    // Mostra os resultados
		    textBox1.Text = peso.ToString("N2") + " kg";
		    textBox3.Text = qu.ToString("N0");
		    textBox4.Text = val.ToString("C");
}
	
	}
}
