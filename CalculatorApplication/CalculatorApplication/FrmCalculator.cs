using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {

        CalculatorClass cal;
        double num1, num2;
        public FrmCalculator()
        {
            cal = new CalculatorClass();
            InitializeComponent();

            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");
            cbOperator.Items.Add("+");
            cbOperator.Items.Add("-");          


            cbOperator.SelectedIndex = 0;

            

        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnEqual_Click(object sender, EventArgs e)
        {

            num1 = Convert.ToDouble(textBoxInput1.Text);
            num2 = Convert.ToDouble(textBoxInput2.Text);

            string op = cbOperator.SelectedItem?.ToString();
            double result = 0;

            switch (op)
            {
                case "+":
                    cal.CalculateEvent += new Formula<double>(cal.GetSum);
                    result = cal.GetSum(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                    break;

                case "-":
                    cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                    result = cal.GetDifference(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                    break;

                case "*":
                    cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                    result = cal.GetProduct(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                    break;

                case "/":
                    cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                    result = cal.GetQuotient(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                    break;

                default:
                    MessageBox.Show("Please choose an operator.");
                    return;
            }

            lblDisplayTotal.Text = result.ToString();


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cbOperator_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
