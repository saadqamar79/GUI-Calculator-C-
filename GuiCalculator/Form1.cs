using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuiCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.ForeColor = Color.White; 
            this.Font = new Font("Segoe UI", 10, FontStyle.Bold); 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen; 
            this.Text = "C# GUI Calculator"; 

            
            txtDisplay.BackColor = Color.Black;  
            txtDisplay.ForeColor = Color.Lime;   
            txtDisplay.Font = new Font("Consolas", 20, FontStyle.Bold); 
            txtDisplay.BorderStyle = BorderStyle.None; 
            txtDisplay.TextAlign = HorizontalAlignment.Right; 

            
            
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(40, 40, 40); 
                    btn.ForeColor = Color.White;                
                    btn.FlatStyle = FlatStyle.Flat;             
                    btn.FlatAppearance.BorderSize = 0;          
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);

                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 80, 80);
                }
            }

           
        }

        //handling arithmetic operators---
        double firstNumber, secondNumber;
        string operation; //---

        //handling buttons---
        private void Form1_Load(object sender, EventArgs e)
        {
            txtDisplay.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "3";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "+";
            operation = "+";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "2";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "-";
            operation = "-";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "7";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "0";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "*";
            operation = "*";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "/";
            operation = "/";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = txtDisplay.Text;

                //  Custom divide-by-zero check
                if (expression.Contains("/0"))
                {
                    MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Safe evaluation
                var result = new DataTable().Compute(expression, "");

                txtDisplay.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input! Please check your expression.\n\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void txtDisplay_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
        }

        //buttons block end!---
    }
}
