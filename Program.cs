using System;
using System.Windows.Forms;

namespace CarRentalSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var login = new UI.LoginForm();
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new UI.MainForm());
        }
    }
}
