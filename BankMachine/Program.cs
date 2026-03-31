namespace BankMachine
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new ATM(1366, 768));
            //Application.Run(new ATM(1920, 1080));
            Application.Run(new ATM(1000, 1000));
        }
    }
}