using System;
using System.Windows.Forms;

namespace WinFormsApp4
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            DatabaseHelper.InitializeDatabase();
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1()); // Login form
        }
        
        
    }
}
