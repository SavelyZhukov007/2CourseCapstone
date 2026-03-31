namespace NoteBook
{
    partial class notebook
    {
        private System.ComponentModel.IContainer components = null;

        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.SuspendLayout();

            this.webView21.Dock = DockStyle.Fill;
            this.webView21.Name = "webView21";

            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 800);
            this.Controls.Add(this.webView21);
            this.Name = "notebook";
            this.Text = "NoteBook";
            this.ResumeLayout(false);
        }
    }
}