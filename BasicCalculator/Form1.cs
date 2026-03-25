using System;
using System.Windows.Forms;

namespace BasicCalculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private string currentOperator = "";
        private bool operatorClicked = false;
        private bool resultShown = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (txtDisplay.Text == "0" || resultShown)
            {
                txtDisplay.Text = btn.Text;
                resultShown = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (txtDisplay.Text == "" || operatorClicked)
                return;

            if (double.TryParse(txtDisplay.Text, out firstNumber))
            {
                currentOperator = btn.Text;
                txtDisplay.Text += currentOperator;
                operatorClicked = true;
                resultShown = false;
            }
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (!operatorClicked || currentOperator == "")
                return;

            string[] parts = txtDisplay.Text.Split(new string[] { currentOperator }, StringSplitOptions.None);

            if (parts.Length != 2 || parts[1] == "")
            {
                MessageBox.Show("Please enter the second number.");
                return;
            }

            double secondNumber;
            double result = 0;

            if (!double.TryParse(parts[1], out secondNumber))
            {
                MessageBox.Show("Invalid input.");
                return;
            }

            switch (currentOperator)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "×":
                    result = firstNumber * secondNumber;
                    break;
                case "÷":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        txtDisplay.Text = "0";
                        ResetCalculator();
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
            resultShown = true;
            operatorClicked = false;
            currentOperator = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            ResetCalculator();
        }

        private void ResetCalculator()
        {
            firstNumber = 0;
            currentOperator = "";
            operatorClicked = false;
            resultShown = false;
        }
    }
}