using System;
using System.Windows.Forms;

namespace calculater
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        double secondNumber = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbOperation.Items.Add("+");
            cmbOperation.Items.Add("-");
            cmbOperation.Items.Add("*");
            cmbOperation.Items.Add("/");
            cmbOperation.SelectedIndex = 0;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = double.Parse(txtFirst.Text);
                secondNumber = double.Parse(txtSecond.Text);

                double result = 0;
                string op = cmbOperation.SelectedItem.ToString();

                switch (op)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "*": result = firstNumber * secondNumber; break;
                    case "/":
                        if (secondNumber != 0)
                            result = firstNumber / secondNumber;
                        else
                        {
                            MessageBox.Show("Cannot divide by zero!", "Error");
                            return;
                        }
                        break;
                }

                txtResult.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers!", "Error");
            }
        }

        private void btnAdd1_Click(object sender, EventArgs e) => ChangeFirstNumber(1);
        private void btnAdd5_Click(object sender, EventArgs e) => ChangeFirstNumber(5);
        private void btnAdd10_Click(object sender, EventArgs e) => ChangeFirstNumber(10);
        private void btnSub1_Click(object sender, EventArgs e) => ChangeFirstNumber(-1);
        private void btnSub5_Click(object sender, EventArgs e) => ChangeFirstNumber(-5);
        private void btnSub10_Click(object sender, EventArgs e) => ChangeFirstNumber(-10);

        private void ChangeFirstNumber(double value)
        {
            double current = 0;
            double.TryParse(txtFirst.Text, out current);
            current += value;
            txtFirst.Text = current.ToString();
        }
    }
}
