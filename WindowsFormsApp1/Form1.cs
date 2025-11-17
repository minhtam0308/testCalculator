using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string textCacular = "";
        //private List<string> list = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textCacular = "";
            textBox1.Text = textCacular;
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '0';
            textBox1.Text = textCacular;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '1';
            textBox1.Text = textCacular;


        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '2';
            textBox1.Text = textCacular;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '3';
            textBox1.Text = textCacular;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '4';
            textBox1.Text = textCacular;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '5';
            textBox1.Text = textCacular;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '6';
            textBox1.Text = textCacular;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '7';
            textBox1.Text = textCacular;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '8';
            textBox1.Text = textCacular;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textCacular = textCacular + '9';
            textBox1.Text = textCacular;
        }

        private void devideBtn_Click(object sender, EventArgs e)
        {
            double check;

            if(textCacular.Length > 0)
            {
                if (!double.TryParse(textCacular[textCacular.Length - 1].ToString(), out check))
                {
                    textCacular = textCacular.Substring(0,textCacular.Length - 1) + "/";
                }
                else
                {
                    textCacular = textCacular + "/";
                }
            }

            textBox1.Text = textCacular;
        }

        private void timesBtn_Click(object sender, EventArgs e)
        {
            double check;

            if (textCacular.Length > 0)
            {
                if (!double.TryParse(textCacular[textCacular.Length - 1].ToString(), out check))
                {
                    textCacular = textCacular.Substring(0, textCacular.Length - 1) + "*";
                }
                else
                {
                    textCacular = textCacular + "*";
                }
            }

            textBox1.Text = textCacular;
        }

        private void minusBtn_Click(object sender, EventArgs e)
        {
            double check;

            if (textCacular.Length > 0)
            {
                if (!double.TryParse(textCacular[textCacular.Length - 1].ToString(), out check))
                {
                    textCacular = textCacular.Substring(0, textCacular.Length - 1) + "-";
                }
                else
                {
                    textCacular = textCacular + "-";
                }
            }

            textBox1.Text = textCacular;
        }

        private void plusBtn_Click(object sender, EventArgs e)
        {
            double check;

            if (textCacular.Length > 0)
            {
                if (!double.TryParse(textCacular[textCacular.Length - 1].ToString(), out check))
                {
                    textCacular = textCacular.Substring(0, textCacular.Length - 1) + "+";
                }
                else
                {
                    textCacular = textCacular + "+";
                }
            }

            textBox1.Text = textCacular;
        }

        private void equaBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string expr = textCacular;

                DataTable dt = new DataTable();
                var result = dt.Compute(expr, "");

                textBox1.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Invalid expression!");
            }
        }
    }
}
