using System;
using System.Windows.Forms;

namespace AnkeTester
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            new TestSelectorForm().ShowDialog();
        }
    }
}