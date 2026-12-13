using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorForm
{
    public partial class Calculator : Form
    {
        private decimal firstNumber = 0;// Stores the first number 
        private string operation = "";//the selected mathematical operator.
        private string currentEntry = "0";// Stores the number currently being entered.
        private bool NewEntry = true;// Checks whether the next number should start a new entry.
        private bool resultShown = false;// Checks whether the result is already displayed.
        private bool errorShown = false;// Checks whether an error message is displayed.
        private string completedExpression = "";// Stores the completed expression 
        private string resultText = "";// calculation result.
        private string DecimalSeparator => CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;// Gets the decimal separator according to regional settings.
        public Calculator()// Constructor
        {
            InitializeComponent();
            Button[] numberButtons =
            {
                btn0, btn00, btn1, btn2, btn3, btn4,// Connect all number buttons to the same event.
                btn5, btn6, btn7, btn8, btn9
            };
            foreach (Button btn in numberButtons)
            {
                btn.Click += Number_Click;
            }
            // Connect mathematical operator buttons.
            btnAddition.Click += Operator_Click;
            btnSubtract.Click += Operator_Click;
            btnMultiply.Click += Operator_Click;
            btnDivide.Click += Operator_Click;
            // Connect other calculator buttons.
            btnEquals.Click += btnEquals_Click;
            btnClear.Click += btnClear_Click;
            btnPercent.Click += btnPercent_Click;
            btnDecimal.Click += btnDecimal_Click;
            btnBackspace.Click += btnBackspace_Click;
            // Configure the calculator display.
            txtDisplay.ReadOnly = true;
            txtDisplay.Multiline = true;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.Text = "0";
        }
        private void UpdateDisplay()// Updates the calculator display.
        {
            if (resultShown)
            {
                txtDisplay.Text = completedExpression + Environment.NewLine + resultText;
            }
            else if (operation == "")
            {
                txtDisplay.Text = currentEntry;
            }
            else if (NewEntry)
            {
                txtDisplay.Text = firstNumber + " " + operation;
            }
            else
            {
                txtDisplay.Text = firstNumber + " " + operation + " " + currentEntry;
            }
        }
        private void ResetCalculator()// Resets all calculator values.
        {
            firstNumber = 0;
            operation = "";
            currentEntry = "0";
            NewEntry = true;
            resultShown = false;
            errorShown = false;
            completedExpression = "";
            resultText = "";
        }
        private void ShowError(string message)// Displays an error message inside the textbox.

        {
            ResetCalculator();
            errorShown = true;
            txtDisplay.Text = message;
        }
        private void Number_Click(object sender, EventArgs e)// Handles number button clicks.
        {
            Button btn = (Button)sender;
            if (resultShown || errorShown)
            {
                ResetCalculator();
            }
            string input = btn.Text;
            if (NewEntry || currentEntry == "0")
            {
                currentEntry = input == "00" ? "0" : input;
                NewEntry = false;
            }
            else
            {
                currentEntry += input;
            }
            UpdateDisplay();
        }
        private void Operator_Click(object sender, EventArgs e)// Handles mathematical operator button clicks.
        {
            Button btn = (Button)sender;
            if (errorShown)
            {
                ResetCalculator();
            }
            if (resultShown)// If a result is displayed, use it for the next calculation.
            {
                firstNumber = decimal.Parse(resultText);
                resultShown = false;
            }
            else if (operation != "" && !NewEntry)
            {
                if (!decimal.TryParse(currentEntry, out decimal secondNumber))
                    return;
                if (!Calculate(secondNumber))
                    return;
                currentEntry = firstNumber.ToString();
            }
            else if (operation == "")
            {
                if (!decimal.TryParse(currentEntry, out decimal number))
                    return;
                firstNumber = number;
            }
            operation = btn.Text;
            NewEntry = true;
            UpdateDisplay();
        }
        private bool Calculate(decimal secondNumber)// Performs the mathematical calculation.
        {
            try
            {
                switch (operation)
                {
                    case "+":
                        firstNumber = firstNumber + secondNumber;
                        break;
                    case "-":
                        firstNumber = firstNumber - secondNumber;
                        break;
                    case "X":
                    case "x":
                    case "*":
                        firstNumber = firstNumber * secondNumber;
                        break;
                    case "/":
                    case "÷":
                        if (secondNumber == 0)
                        {
                            ShowError("Cannot divide by zero!");
                            return false;
                        }
                        firstNumber = firstNumber / secondNumber;
                        break;
                    default:
                        return false;
                }
                return true;
            }
            catch (OverflowException)
            {
                ShowError("Number is too large!");
                return false;
            }
        }
        private void btnEquals_Click(object sender, EventArgs e)// Handles the equals button.
        {
            if (errorShown)
            {
                ResetCalculator();
                UpdateDisplay();
                return;
            }
            if (operation == "" || NewEntry || resultShown)
                return;
            if (!decimal.TryParse(currentEntry, out decimal secondNumber))
                return;
            completedExpression = firstNumber + " " + operation + " " + currentEntry + " =";
            if (!Calculate(secondNumber))
                return;
            resultText = firstNumber.ToString(CultureInfo.CurrentCulture);
            resultShown = true;
            NewEntry = true;
            operation = "";
            UpdateDisplay();
        }
        private void btnClear_Click(object sender, EventArgs e)// Handles the clear button.
        {
            ResetCalculator();
            UpdateDisplay();
        }
        private void btnPercent_Click(object sender, EventArgs e)// Handles the percentage button.
        {
            if (resultShown || errorShown || NewEntry)
                return;
            if (!decimal.TryParse(currentEntry, out decimal number))
                return;
            if (operation == "+" || operation == "-")// Calculate percentage based on the first number for + and -.
            {
                number = firstNumber * number / 100;
            }
            else
            {
                number = number / 100;
            }
            currentEntry = number.ToString(CultureInfo.CurrentCulture);
            UpdateDisplay();
        }
        private void btnDecimal_Click(object sender, EventArgs e)// Handles the decimal button.
        {
            if (resultShown || errorShown)
            {
                ResetCalculator();
            }
            if (NewEntry)
            {
                currentEntry = "0" + DecimalSeparator;
                NewEntry = false;
            }
            else if (!currentEntry.Contains(DecimalSeparator))
            {
                currentEntry += DecimalSeparator;
            }
            UpdateDisplay();
        }
        private void btnBackspace_Click(object sender, EventArgs e)// Handles the backspace button.
        {
            if (errorShown)
            {
                ResetCalculator();
                UpdateDisplay();
                return;
            }
            if (resultShown || NewEntry)
                return;
            if (currentEntry.Length > 1)
            {
                currentEntry = currentEntry.Substring(0,currentEntry.Length - 1);
            }
            else
            {
                currentEntry = "0";
                NewEntry = true;
            }
            UpdateDisplay();
        }
    }
}