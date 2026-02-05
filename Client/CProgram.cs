using System;
using System.Windows.Forms;

namespace YCClientMessages
{
    static class CProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FrmLogin frmLogin = new FrmLogin();
            frmLogin.ShowDialog();

            if (frmLogin.Success)
            {
                Application.Run(new FrmDashBoard());
            }
        }
    }
}
