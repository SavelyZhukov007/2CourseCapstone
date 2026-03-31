// ================================================
// calc.Designer.cs
// ================================================
namespace Calculator
{
    partial class calc
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btnMC;
        private System.Windows.Forms.Button btnMR;
        private System.Windows.Forms.Button btnMPlus;
        private System.Windows.Forms.Button btnMS;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.Button btnSin;
        private System.Windows.Forms.Button btnCos;
        private System.Windows.Forms.Button btnTan;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Button btnLn;
        private System.Windows.Forms.Button btnSqrt;
        private System.Windows.Forms.Button btnPow;
        private System.Windows.Forms.Button btnSquare;
        private System.Windows.Forms.Button btnPi;
        private System.Windows.Forms.Button btnE;
        private System.Windows.Forms.Button btnFactorial;
        private System.Windows.Forms.Button btnOneOverX;
        private System.Windows.Forms.Button btnMemoryRecall;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.btnMC = new System.Windows.Forms.Button();
            this.btnMR = new System.Windows.Forms.Button();
            this.btnMPlus = new System.Windows.Forms.Button();
            this.btnMS = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnEquals = new System.Windows.Forms.Button();
            this.btnSin = new System.Windows.Forms.Button();
            this.btnCos = new System.Windows.Forms.Button();
            this.btnTan = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.btnLn = new System.Windows.Forms.Button();
            this.btnSqrt = new System.Windows.Forms.Button();
            this.btnPow = new System.Windows.Forms.Button();
            this.btnSquare = new System.Windows.Forms.Button();
            this.btnPi = new System.Windows.Forms.Button();
            this.btnE = new System.Windows.Forms.Button();
            this.btnFactorial = new System.Windows.Forms.Button();
            this.btnOneOverX = new System.Windows.Forms.Button();
            this.btnMemoryRecall = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // txtDisplay
            this.txtDisplay.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplay.Location = new System.Drawing.Point(12, 12);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDisplay.Size = new System.Drawing.Size(620, 80);
            this.txtDisplay.TabIndex = 0;

            // Memory buttons
            this.btnMC.Text = "MC"; this.btnMC.Location = new System.Drawing.Point(12, 110); this.btnMC.Size = new System.Drawing.Size(60, 50);
            this.btnMR.Text = "MR"; this.btnMR.Location = new System.Drawing.Point(82, 110); this.btnMR.Size = new System.Drawing.Size(60, 50);
            this.btnMPlus.Text = "M+"; this.btnMPlus.Location = new System.Drawing.Point(152, 110); this.btnMPlus.Size = new System.Drawing.Size(60, 50);
            this.btnMS.Text = "MS"; this.btnMS.Location = new System.Drawing.Point(222, 110); this.btnMS.Size = new System.Drawing.Size(60, 50);
            this.btnMemoryRecall.Text = "MR"; this.btnMemoryRecall.Location = new System.Drawing.Point(292, 110); this.btnMemoryRecall.Size = new System.Drawing.Size(60, 50);

            // Clear / Backspace / %
            this.btnClear.Text = "C"; this.btnClear.Location = new System.Drawing.Point(372, 110); this.btnClear.Size = new System.Drawing.Size(60, 50);
            this.btnBackspace.Text = "←"; this.btnBackspace.Location = new System.Drawing.Point(442, 110); this.btnBackspace.Size = new System.Drawing.Size(60, 50);
            this.btnPercent.Text = "%"; this.btnPercent.Location = new System.Drawing.Point(512, 110); this.btnPercent.Size = new System.Drawing.Size(60, 50);
            this.btnDivide.Text = "÷"; this.btnDivide.Location = new System.Drawing.Point(582, 110); this.btnDivide.Size = new System.Drawing.Size(60, 50);

            // Row 1 (7 8 9 ×)
            this.btn7.Text = "7"; this.btn7.Location = new System.Drawing.Point(12, 170); this.btn7.Size = new System.Drawing.Size(60, 50);
            this.btn8.Text = "8"; this.btn8.Location = new System.Drawing.Point(82, 170); this.btn8.Size = new System.Drawing.Size(60, 50);
            this.btn9.Text = "9"; this.btn9.Location = new System.Drawing.Point(152, 170); this.btn9.Size = new System.Drawing.Size(60, 50);
            this.btnMultiply.Text = "×"; this.btnMultiply.Location = new System.Drawing.Point(222, 170); this.btnMultiply.Size = new System.Drawing.Size(60, 50);

            // Row 2 (4 5 6 -)
            this.btn4.Text = "4"; this.btn4.Location = new System.Drawing.Point(12, 230); this.btn4.Size = new System.Drawing.Size(60, 50);
            this.btn5.Text = "5"; this.btn5.Location = new System.Drawing.Point(82, 230); this.btn5.Size = new System.Drawing.Size(60, 50);
            this.btn6.Text = "6"; this.btn6.Location = new System.Drawing.Point(152, 230); this.btn6.Size = new System.Drawing.Size(60, 50);
            this.btnMinus.Text = "-"; this.btnMinus.Location = new System.Drawing.Point(222, 230); this.btnMinus.Size = new System.Drawing.Size(60, 50);

            // Row 3 (1 2 3 +)
            this.btn1.Text = "1"; this.btn1.Location = new System.Drawing.Point(12, 290); this.btn1.Size = new System.Drawing.Size(60, 50);
            this.btn2.Text = "2"; this.btn2.Location = new System.Drawing.Point(82, 290); this.btn2.Size = new System.Drawing.Size(60, 50);
            this.btn3.Text = "3"; this.btn3.Location = new System.Drawing.Point(152, 290); this.btn3.Size = new System.Drawing.Size(60, 50);
            this.btnPlus.Text = "+"; this.btnPlus.Location = new System.Drawing.Point(222, 290); this.btnPlus.Size = new System.Drawing.Size(60, 50);

            // Row 4 (0 . =)
            this.btn0.Text = "0"; this.btn0.Location = new System.Drawing.Point(12, 350); this.btn0.Size = new System.Drawing.Size(130, 50);
            this.btnDecimal.Text = "."; this.btnDecimal.Location = new System.Drawing.Point(152, 350); this.btnDecimal.Size = new System.Drawing.Size(60, 50);
            this.btnEquals.Text = "="; this.btnEquals.Location = new System.Drawing.Point(222, 350); this.btnEquals.Size = new System.Drawing.Size(60, 50);

            // Scientific column
            this.btnSin.Text = "sin"; this.btnSin.Location = new System.Drawing.Point(292, 170); this.btnSin.Size = new System.Drawing.Size(60, 50);
            this.btnCos.Text = "cos"; this.btnCos.Location = new System.Drawing.Point(362, 170); this.btnCos.Size = new System.Drawing.Size(60, 50);
            this.btnTan.Text = "tan"; this.btnTan.Location = new System.Drawing.Point(432, 170); this.btnTan.Size = new System.Drawing.Size(60, 50);
            this.btnLog.Text = "log"; this.btnLog.Location = new System.Drawing.Point(502, 170); this.btnLog.Size = new System.Drawing.Size(60, 50);
            this.btnLn.Text = "ln"; this.btnLn.Location = new System.Drawing.Point(572, 170); this.btnLn.Size = new System.Drawing.Size(60, 50);

            this.btnSqrt.Text = "√"; this.btnSqrt.Location = new System.Drawing.Point(292, 230); this.btnSqrt.Size = new System.Drawing.Size(60, 50);
            this.btnSquare.Text = "x²"; this.btnSquare.Location = new System.Drawing.Point(362, 230); this.btnSquare.Size = new System.Drawing.Size(60, 50);
            this.btnPow.Text = "xʸ"; this.btnPow.Location = new System.Drawing.Point(432, 230); this.btnPow.Size = new System.Drawing.Size(60, 50);
            this.btnOneOverX.Text = "1/x"; this.btnOneOverX.Location = new System.Drawing.Point(502, 230); this.btnOneOverX.Size = new System.Drawing.Size(60, 50);
            this.btnFactorial.Text = "n!"; this.btnFactorial.Location = new System.Drawing.Point(572, 230); this.btnFactorial.Size = new System.Drawing.Size(60, 50);

            this.btnPi.Text = "π"; this.btnPi.Location = new System.Drawing.Point(292, 290); this.btnPi.Size = new System.Drawing.Size(60, 50);
            this.btnE.Text = "e"; this.btnE.Location = new System.Drawing.Point(362, 290); this.btnE.Size = new System.Drawing.Size(60, 50);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 420);
            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.btnMC); this.Controls.Add(this.btnMR); this.Controls.Add(this.btnMPlus); this.Controls.Add(this.btnMS); this.Controls.Add(this.btnMemoryRecall);
            this.Controls.Add(this.btnClear); this.Controls.Add(this.btnBackspace); this.Controls.Add(this.btnPercent); this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.btn7); this.Controls.Add(this.btn8); this.Controls.Add(this.btn9); this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btn4); this.Controls.Add(this.btn5); this.Controls.Add(this.btn6); this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btn1); this.Controls.Add(this.btn2); this.Controls.Add(this.btn3); this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.btn0); this.Controls.Add(this.btnDecimal); this.Controls.Add(this.btnEquals);
            this.Controls.Add(this.btnSin); this.Controls.Add(this.btnCos); this.Controls.Add(this.btnTan); this.Controls.Add(this.btnLog); this.Controls.Add(this.btnLn);
            this.Controls.Add(this.btnSqrt); this.Controls.Add(this.btnSquare); this.Controls.Add(this.btnPow); this.Controls.Add(this.btnOneOverX); this.Controls.Add(this.btnFactorial);
            this.Controls.Add(this.btnPi); this.Controls.Add(this.btnE);

            this.Text = "Calculator - Научный";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}