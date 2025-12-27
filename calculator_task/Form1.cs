using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculator_task
{
    public partial class Form1 : Form
    {
        bool chk = true;
        bool res=false;
        float result;
        char op = '$';
        float lastOperand;

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txt.Text += "2";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            txt.Text = "";
            chk = true;
            res = false;
            result=0;
            op = '$';
            lastOperand = 0;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (txt.Text.Contains("+") || txt.Text.Contains("-") || txt.Text.Contains("*") || txt.Text.Contains("/") || txt.Text == "")
            { return; }
            txt.Text += "/";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if(txt.Text!="0") { txt.Text += "0"; }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txt.Text += "9";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txt.Text += "1";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txt.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txt.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txt.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txt.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txt.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txt.Text += "8";
        }

        private void btndot_Click(object sender, EventArgs e)
        {
            //bool chk = true;
            //already got a .
            if (txt.Text.Contains("."))
            {
                if (chk == false)
                {
                    return;
                }

                if (txt.Text.Contains("+") || txt.Text.Contains("-") ||
                    txt.Text.Contains("*") || txt.Text.Contains("/"))
                {
                    txt.Text += ".";
                    chk = false;
                    return;
                }
                else
                {
                    return;
                }
            }
            //adding . at the begining
            if (txt.Text == "")
            {
                txt.Text += "0.";
                return;
            }
            //usual case
            txt.Text += ".";
        }

        private void btnsum_Click(object sender, EventArgs e)
        {
           
            if (txt.Text.Contains("+")|| txt.Text.Contains("-")|| txt.Text.Contains("*")|| txt.Text.Contains("/")||txt.Text=="") 
                { return; }
            txt.Text += "+";
            
        }

        private void btnequal_Click(object sender, EventArgs e)
        {
            string num1 = "";
            string num2 = "";
            string str = txt.Text;

            bool flag = true;
            
            float ans = 0;

            if (res)
            {
                if (op == '+') result += lastOperand;
                else if (op == '-') result -= lastOperand;
                else if (op == '*') result *= lastOperand;
                else if (op == '/') result /= lastOperand;

                txt.Text = result.ToString();
                return;
            }

            foreach (char i in str)
            {
                
                if (flag && i != '+' && i != '-' && i != '*' && i != '/')
                {
                    num1 += i;
                }
                else if (i == '+' || i == '-' || i == '*' || i == '/')
                {
                    op = i;
                    flag = false;
                }
                else if (!flag)
                {
                    num2 += i;
                }
            }
            //ERROR CHECK
            if (res==false&&(op == '$' || num1 == "" || num2 == ""))
            {
                txt.Text = "ERROR";
                return;
            }
            //OPERATION
            float a = float.Parse(num1);
            float b = float.Parse(num2);
            lastOperand = b;

            if (op == '+') { ans = a + b; result = ans; res = true; }
            else if (op == '-') { ans = a - b; result = ans; res = true; }
            else if (op == '*') { ans = a * b; result = ans; res = true; }
            else if (op == '/') { ans = a / b; result = ans; res = true; }

            txt.Text = ans.ToString();
        }

        private void btnsub_Click(object sender, EventArgs e)
        {
            if (txt.Text.Contains("+") || txt.Text.Contains("-") || txt.Text.Contains("*") || txt.Text.Contains("/") || txt.Text == "")
            { return; }
            txt.Text += "-";
        }

        private void btnmul_Click(object sender, EventArgs e)
        {
            if (txt.Text.Contains("+") || txt.Text.Contains("-") || txt.Text.Contains("*") || txt.Text.Contains("/") || txt.Text == "")
            { return; }
            txt.Text += "*";
        }
    }
}
