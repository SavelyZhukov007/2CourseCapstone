namespace TaGame
{
    partial class tag
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private TaGame.BufferedPanel panelGame;
        private System.Windows.Forms.Label lblMoves;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnHint;
        private System.Windows.Forms.Button btnTraining;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.panelGame = new TaGame.BufferedPanel();
            this.lblMoves = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.btnSolve = new System.Windows.Forms.Button();
            this.btnHint = new System.Windows.Forms.Button();
            this.btnTraining = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // menuStrip
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(18, 18, 24);
            this.menuStrip.ForeColor = System.Drawing.Color.FromArgb(200, 200, 220);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuGame });
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);

            this.menuGame.Text = "Игра";
            this.menuGame.ForeColor = System.Drawing.Color.FromArgb(200, 200, 220);
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuNew, this.menuExit });

            this.menuNew.Text = "Новая игра        F2";
            this.menuNew.Click += new System.EventHandler(this.menuNew_Click);

            this.menuExit.Text = "Выход";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Text = "ПЯТНАШКИ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 210, 80);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;

            // lblMoves
            this.lblMoves.AutoSize = false;
            this.lblMoves.Text = "Ходов: 0";
            this.lblMoves.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoves.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblMoves.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblMoves.BackColor = System.Drawing.Color.Transparent;

            // lblTime
            this.lblTime.AutoSize = false;
            this.lblTime.Text = "Время: 0:00";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblTime.BackColor = System.Drawing.Color.Transparent;

            // panelGame
            this.panelGame.BackColor = System.Drawing.Color.FromArgb(14, 14, 20);
            this.panelGame.Paint += new System.Windows.Forms.PaintEventHandler(this.panelGame_Paint);
            this.panelGame.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelGame_MouseClick);

            // gameTimer
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);

            // btnSolve
            this.btnSolve.Text = "▶ Решить";
            this.btnSolve.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSolve.BackColor = System.Drawing.Color.FromArgb(35, 80, 170);
            this.btnSolve.ForeColor = System.Drawing.Color.White;
            this.btnSolve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolve.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(80, 140, 255);
            this.btnSolve.FlatAppearance.BorderSize = 1;
            this.btnSolve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);

            // btnHint
            this.btnHint.Text = "💡 Подсказка";
            this.btnHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHint.BackColor = System.Drawing.Color.FromArgb(25, 100, 50);
            this.btnHint.ForeColor = System.Drawing.Color.White;
            this.btnHint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 200, 100);
            this.btnHint.FlatAppearance.BorderSize = 1;
            this.btnHint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHint.Click += new System.EventHandler(this.btnHint_Click);

            // btnTraining
            this.btnTraining.Text = "🎓 Тренировка";
            this.btnTraining.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTraining.BackColor = System.Drawing.Color.FromArgb(100, 60, 20);
            this.btnTraining.ForeColor = System.Drawing.Color.White;
            this.btnTraining.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraining.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 150, 50);
            this.btnTraining.FlatAppearance.BorderSize = 1;
            this.btnTraining.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTraining.Click += new System.EventHandler(this.btnTraining_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(14, 14, 20);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMoves);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.panelGame);
            this.Controls.Add(this.btnSolve);
            this.Controls.Add(this.btnHint);
            this.Controls.Add(this.btnTraining);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Text = "TaGame — Пятнашки";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tag_KeyDown);
            this.Resize += new System.EventHandler(this.tag_Resize);
            this.Load += new System.EventHandler(this.tag_Load);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}