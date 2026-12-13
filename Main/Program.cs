using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;


namespace Main
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool keepRunning = true;

            while (keepRunning)
            {
                DialogResult loginResult;
                using (Login_Form loginForm = new Login_Form())
                {
                    loginResult = loginForm.ShowDialog();
                }

                if (loginResult != DialogResult.OK)
                {
                    keepRunning = false;
                }
                else
                {
                    MainForm mainForm = new MainForm();
                    Application.Run(mainForm);

                    // The main window was closed, so nobody is logged in anymore.
                    Session.CurrentUser = null;

                    // Go back to the login screen only if the user chose "Sign Out".
                    keepRunning = mainForm.SignOutRequested;
                }
            }
        }
    }
}
