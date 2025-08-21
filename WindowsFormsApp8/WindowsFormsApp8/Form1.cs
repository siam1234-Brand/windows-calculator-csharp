using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        double num1,result;
        string sign;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(textBox1.Text))
            //    return;
            textBox1.Text += "1";
        }

        private void button4_Click(object sender, EventArgs e)
        {
  
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "";
            sign = "/";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return;
            num1 = Convert.ToDouble(textBox1.Text);
            sign = "x";
            textBox1.Text = "";
           

        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return;
           
            num1 = Convert.ToDouble(textBox1.Text);
            sign = "-";
            textBox1.Text = "";
           
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))

            {

                if (textBox1.Text == "")

                    textBox1.Text = "0.";

                else

                    textBox1.Text += ".";




            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return;
            
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "";
            sign = "+";
        }



        private void button17_Click(object sender, EventArgs e)
        {
            double num2 = Convert.ToDouble(textBox1.Text);
            if (sign == "+")
            {
                result = num1 + num2;
            }
            else if(sign == "-"){
                result = num1 - num2;
            }
            else if (sign == "x")
            {
                result = num1 * num2;
            }
            else if (sign == "/")
            {
                result =(double) num1 / num2;
            }

            textBox1.Text = Convert.ToString(result);

        }


        
      
    }
}
