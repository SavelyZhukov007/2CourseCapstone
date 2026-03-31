namespace AnkeTester
{
    partial class tester
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblQuestionNumber;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Panel panelAnswers;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnFinish;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblQuestionNumber = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.panelAnswers = new System.Windows.Forms.Panel();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnFinish = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.Red;
            this.lblTimer.Location = new System.Drawing.Point(12, 12);
            this.lblTimer.Size = new System.Drawing.Size(626, 30);
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblQuestionNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQuestionNumber.ForeColor = System.Drawing.Color.Gray;
            this.lblQuestionNumber.Location = new System.Drawing.Point(12, 48);
            this.lblQuestionNumber.Size = new System.Drawing.Size(626, 22);

            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.Location = new System.Drawing.Point(12, 75);
            this.lblQuestion.Size = new System.Drawing.Size(626, 70);

            this.panelAnswers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAnswers.Location = new System.Drawing.Point(12, 150);
            this.panelAnswers.Size = new System.Drawing.Size(626, 290);
            this.panelAnswers.AutoScroll = true;

            this.btnPrevious.Location = new System.Drawing.Point(12, 458);
            this.btnPrevious.Size = new System.Drawing.Size(140, 42);
            this.btnPrevious.Text = "← Назад";
            this.btnPrevious.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnNext.Location = new System.Drawing.Point(162, 458);
            this.btnNext.Size = new System.Drawing.Size(140, 42);
            this.btnNext.Text = "Вперёд →";
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnFinish.Location = new System.Drawing.Point(498, 458);
            this.btnFinish.Size = new System.Drawing.Size(140, 42);
            this.btnFinish.Text = "Завершить";
            this.btnFinish.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFinish.BackColor = System.Drawing.Color.LightGreen;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(650, 515);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblQuestionNumber);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.panelAnswers);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnFinish);

            this.Text = "AnkeTester";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);

            this.ResumeLayout(false);
        }
    }
}