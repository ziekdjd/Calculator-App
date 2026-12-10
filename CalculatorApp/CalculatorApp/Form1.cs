using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class CalculatorApp : Form
    {
        public CalculatorApp()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Length > 0)
            {
                richTextBox1.Text = richTextBox1.Text.Substring(0, richTextBox1.Text.Length - 1);
            }
        }

        private void buttonce_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void buttonc_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void buttonsqr_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = (Math.Sqrt(double.Parse(richTextBox1.Text))).ToString();
        }

        private void button0_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "9";
        }

        private void buttondot_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += ".";
        }

        private void buttonplus_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "+";
        }

        private void buttonminus_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "-";
        }

        private void buttonmultiply_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "*";
        }

        private void buttondivide_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "/";
        }

        private void buttonpercent_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += "%";
        }

        private void buttoneq_Click(object sender, EventArgs e)
        {
            string expression = richTextBox1.Text.Trim();

            if (expression.Length == 0)
            {
                MessageBox.Show("Please enter a number or arithmetic expression.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (char character in expression)
            {
                if (!char.IsDigit(character) && character != '+' && character != '-' &&
                    character != '*' && character != '/' && character != '%' &&
                    character != '.' && character != '(' && character != ')')
                {
                    MessageBox.Show("Input must contain only numbers and arithmetic operators.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                richTextBox1.Text = new DataTable().Compute(expression, null).ToString();
            }
            catch (SyntaxErrorException)
            {
                MessageBox.Show("The arithmetic expression is invalid.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (EvaluateException)
            {
                MessageBox.Show("The arithmetic expression could not be calculated.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
