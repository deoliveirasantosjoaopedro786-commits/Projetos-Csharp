/*
 * Created by SharpDevelop.
 * User: deoli
 * Date: 15/04/2025
 * Time: 19:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Brincacomigo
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
			double qtedi1, qtedi2, qtedi3, qtedi4, qtedi5, qtedi6, qtedf1, qtedf2, qtedf3, qtedf4, qtedf5, qtedf6, preço1, preço2, preço3, preço4, preço5, preço6, calculoqted1, calculoqted2, calculoqted3, calculoqted4, calculoqted5, calculoqted6, calculolucro1, calculolucro2, calculolucro3, calculolucro4, calculolucro5, calculolucro6, valorfinal;
			preço1 = double.Parse(textBox7.Text);
			preço2 = double.Parse(textBox8.Text);
			preço3 = double.Parse(textBox9.Text);
			preço4 = double.Parse(textBox10.Text);
			preço5 = double.Parse(textBox11.Text);
			preço6 = double.Parse(textBox12.Text);
			
			qtedi1 = double.Parse(textBox13.Text);
			qtedi2 = double.Parse(textBox14.Text);
			qtedi3 = double.Parse(textBox15.Text);
			qtedi4 = double.Parse(textBox16.Text);
			qtedi5 = double.Parse(textBox17.Text);
		    qtedi6 = double.Parse(textBox18.Text);
		    
			qtedf1 = double.Parse(textBox19.Text);
			qtedf2 = double.Parse(textBox20.Text);
			qtedf3 = double.Parse(textBox21.Text);
			qtedf4 = double.Parse(textBox22.Text);
			qtedf5 = double.Parse(textBox23.Text);
		    qtedf6 = double.Parse(textBox24.Text);
		    
		    calculoqted1 = qtedi1 - qtedf1;
		    calculoqted2 = qtedi2 - qtedf2;
		    calculoqted3 = qtedi3 - qtedf3;
		    calculoqted4 = qtedi4 - qtedf4;
		    calculoqted5 = qtedi5 - qtedf5;
		    calculoqted6 = qtedi6 - qtedf6;
		    
		    calculolucro1 = preço1*calculoqted1;
		    calculolucro2 = preço2*calculoqted2;
		    calculolucro3 = preço3*calculoqted3;
		    calculolucro4 = preço4*calculoqted4;
		    calculolucro5 = preço5*calculoqted5;
		    calculolucro6 = preço6*calculoqted6;
		    
		    valorfinal = calculolucro1 + calculolucro2 + calculolucro3 + calculolucro4 + calculolucro5 + calculolucro6;
		    textBox37.Text = valorfinal.ToString("C");
		    
		    
		    textBox36.Text = calculoqted1.ToString();
		    textBox35.Text = calculoqted2.ToString();
		    textBox34.Text = calculoqted3.ToString();
		    textBox33.Text = calculoqted4.ToString();
		    textBox32.Text = calculoqted5.ToString();
		    textBox31.Text = calculoqted6.ToString();
		    
		    textBox30.Text = calculolucro1.ToString("C");
		    textBox29.Text = calculolucro2.ToString("C");
		    textBox28.Text = calculolucro3.ToString("C");
		    textBox27.Text = calculolucro4.ToString("C");
		    textBox26.Text = calculolucro5.ToString("C");
		    textBox25.Text = calculolucro6.ToString("C");
		    
		    
		    
		  
		    
		}
		
	
	
		
	}
}
