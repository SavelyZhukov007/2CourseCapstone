using System;
using System.Windows.Forms;

namespace Calculator
{
    public partial class calc : Form
    {
        private double result = 0;
        private double memory = 0;
        private string currentOperation = "";
        private bool isNewNumber = true;

        public calc()
        {
            InitializeComponent();
            txtDisplay.Text = "0";

            this.KeyPreview = true;
            this.KeyDown += Calc_KeyDown;

            AttachButtonEvents();
        }

        private void AttachButtonEvents()
        {
            // Цифры
            btn0.Click += (s, e) => Digit('0');
            btn1.Click += (s, e) => Digit('1');
            btn2.Click += (s, e) => Digit('2');
            btn3.Click += (s, e) => Digit('3');
            btn4.Click += (s, e) => Digit('4');
            btn5.Click += (s, e) => Digit('5');
            btn6.Click += (s, e) => Digit('6');
            btn7.Click += (s, e) => Digit('7');
            btn8.Click += (s, e) => Digit('8');
            btn9.Click += (s, e) => Digit('9');

            // Операции
            btnPlus.Click += (s, e) => Operator("+");
            btnMinus.Click += (s, e) => Operator("-");
            btnMultiply.Click += (s, e) => Operator("×");
            btnDivide.Click += (s, e) => Operator("÷");
            btnEquals.Click += (s, e) => EqualsPressed();

            // Научные
            btnSin.Click += ScientificButton_Click;
            btnCos.Click += ScientificButton_Click;
            btnTan.Click += ScientificButton_Click;
            btnLog.Click += ScientificButton_Click;
            btnLn.Click += ScientificButton_Click;
            btnSqrt.Click += ScientificButton_Click;
            btnSquare.Click += ScientificButton_Click;
            btnPow.Click += ScientificButton_Click;
            btnFactorial.Click += ScientificButton_Click;
            btnOneOverX.Click += ScientificButton_Click;
            btnPi.Click += ScientificButton_Click;
            btnE.Click += ScientificButton_Click;

            // Память и доп.
            btnMC.Click += (s, e) => memory = 0;
            btnMR.Click += (s, e) => { txtDisplay.Text = memory.ToString(); isNewNumber = true; };
            btnMPlus.Click += (s, e) => memory += double.Parse(txtDisplay.Text);
            btnMS.Click += (s, e) => memory = double.Parse(txtDisplay.Text);

            btnClear.Click += ClearButton_Click;
            btnBackspace.Click += (s, e) => Backspace();
            btnPercent.Click += (s, e) => txtDisplay.Text = (double.Parse(txtDisplay.Text) / 100).ToString();
            btnDecimal.Click += (s, e) => { if (!txtDisplay.Text.Contains(".")) txtDisplay.Text += "."; };
        }

        // ====================== КЛАВИАТУРА ======================
        private void Calc_KeyDown(object sender, KeyEventArgs e)
        {
            // Цифры (обычные + NumPad)
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                Digit((char)('0' + (e.KeyCode - Keys.D0)));
                e.Handled = true; return;
            }
            if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            {
                Digit((char)('0' + (e.KeyCode - Keys.NumPad0)));
                e.Handled = true; return;
            }

            // Операции
            if (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add)          // +
            {
                Operator("+");
                e.Handled = true; return;
            }
            if (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract)    // -
            {
                Operator("-");
                e.Handled = true; return;
            }
            if ((e.KeyCode == Keys.D8 && e.Shift) || e.KeyCode == Keys.Multiply) // ×
            {
                Operator("×");
                e.Handled = true; return;
            }
            if ((e.KeyCode == Keys.Oem2 && e.Shift) || e.KeyCode == Keys.Divide) // ÷
            {
                Operator("÷");
                e.Handled = true; return;
            }

            // Равно
            if (e.KeyCode == Keys.Enter || (e.KeyCode == Keys.Oemplus && e.Shift))
            {
                EqualsPressed();
                e.Handled = true; return;
            }

            // Backspace и Clear
            if (e.KeyCode == Keys.Back)
            {
                Backspace();
                e.Handled = true; return;
            }
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.C)
            {
                ClearButton_Click(null, null);
                e.Handled = true; return;
            }

            // Процент
            if (e.KeyCode == Keys.D5 && e.Shift)
            {
                btnPercent.PerformClick();
                e.Handled = true; return;
            }

            // Научные функции
            switch (e.KeyCode)
            {
                // Научные функции
                case Keys.S: btnSin.PerformClick(); e.Handled = true; break;
                case Keys.O: btnCos.PerformClick(); e.Handled = true; break;
                case Keys.T: btnTan.PerformClick(); e.Handled = true; break;
                case Keys.L: btnLog.PerformClick(); e.Handled = true; break;
                case Keys.N: btnLn.PerformClick(); e.Handled = true; break;
                case Keys.Q: btnSqrt.PerformClick(); e.Handled = true; break;
                case Keys.R: btnSquare.PerformClick(); e.Handled = true; break;
                case Keys.F: btnFactorial.PerformClick(); e.Handled = true; break;
                case Keys.I: btnOneOverX.PerformClick(); e.Handled = true; break;

                // Ctrl + P = π  (специфичный случай должен идти первым!)
                case Keys.P when e.Control:
                    btnPi.PerformClick();
                    e.Handled = true; break;

                // xʸ (обычный P)
                case Keys.P:
                    btnPow.PerformClick();
                    e.Handled = true; break;

                // Ctrl + E = e
                case Keys.E when e.Control:
                    btnE.PerformClick();
                    e.Handled = true; break;
            }
        }

        private void Digit(char digit)
        {
            if (isNewNumber)
            {
                txtDisplay.Text = digit.ToString();
                isNewNumber = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }
        }

        private void Operator(string op)
        {
            currentOperation = op;
            result = double.Parse(txtDisplay.Text);
            isNewNumber = true;
        }

        private void EqualsPressed()
        {
            string text = txtDisplay.Text.Trim().ToLower();

            // Проверка команды помощи
            if (text == "help" || text == "h")
            {
                ShowHelpWindow();
                return;
            }

            if (string.IsNullOrEmpty(currentOperation)) return;

            double second = double.Parse(txtDisplay.Text);
            switch (currentOperation)
            {
                case "+": result += second; break;
                case "-": result -= second; break;
                case "×": result *= second; break;
                case "÷": if (second != 0) result /= second; break;
                case "^": result = Math.Pow(result, second); break;
            }
            txtDisplay.Text = result.ToString();
            isNewNumber = true;
            currentOperation = "";
        }

        private void Backspace()
        {
            if (txtDisplay.Text.Length > 1)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            else
                txtDisplay.Text = "0";
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            result = 0;
            currentOperation = "";
            isNewNumber = true;
        }

        private void ScientificButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            double num = double.Parse(txtDisplay.Text);

            switch (btn.Text)
            {
                case "sin": txtDisplay.Text = Math.Sin(num * Math.PI / 180).ToString(); break;
                case "cos": txtDisplay.Text = Math.Cos(num * Math.PI / 180).ToString(); break;
                case "tan": txtDisplay.Text = Math.Tan(num * Math.PI / 180).ToString(); break;
                case "log": txtDisplay.Text = Math.Log10(num).ToString(); break;
                case "ln": txtDisplay.Text = Math.Log(num).ToString(); break;
                case "√": txtDisplay.Text = Math.Sqrt(num).ToString(); break;
                case "x²": txtDisplay.Text = Math.Pow(num, 2).ToString(); break;
                case "xʸ":
                    result = num;
                    currentOperation = "^";
                    isNewNumber = true;
                    return;
                case "n!": txtDisplay.Text = Factorial((int)num).ToString(); break;
                case "1/x": txtDisplay.Text = (1 / num).ToString(); break;
                case "π": txtDisplay.Text = Math.PI.ToString(); break;
                case "e": txtDisplay.Text = Math.E.ToString(); break;
            }

            if (currentOperation == "^")
            {
                txtDisplay.Text = Math.Pow(result, num).ToString();
                currentOperation = "";
            }
            isNewNumber = true;
        }

        private long Factorial(int n)
        {
            if (n < 0) return 0;
            long fact = 1;
            for (int i = 2; i <= n; i++) fact *= i;
            return fact;
        }

        // ====================== ОКНО СПРАВКИ ======================
        private void ShowHelpWindow()
        {
            using var helpForm = new HelpForm();
            helpForm.ShowDialog(this);
        }

        // Внутренний класс окна помощи
        private class HelpForm : Form
        {
            public HelpForm()
            {
                this.Text = "Справка по клавишам — Calculator";
                this.Size = new System.Drawing.Size(520, 480);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;

                var tb = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill,
                    Font = new System.Drawing.Font("Consolas", 10F),
                    Text = @"Горячие клавиши:

Цифры и точка:
  0-9, NumPad 0-9, . (или ,)

Операции:
  +          →  +  или  Shift + =
  -          →  -
  ×          →  *  или  Shift + 8
  ÷          →  /  или  Shift + /
  =          →  Enter  или  =

Управление:
  Backspace  →  удалить последний символ
  Esc или C  →  очистить всё
  %          →  Shift + 5

Научные функции:
  S          →  sin
  O          →  cos
  T          →  tan
  L          →  log
  N          →  ln
  Q          →  √
  R          →  x²
  P          →  xʸ
  F          →  n!
  I          →  1/x

Специальные:
  Ctrl + P   →  π
  Ctrl + E   →  e

Команда помощи:
  help  или  h  + Enter  →  это окно"
                };

                this.Controls.Add(tb);
            }
        }
    }
}