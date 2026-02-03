using System;
using System.Windows.Forms;

namespace YCCenterMessages
{
    static class CProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (!(CHelper.TestDB()))
            {
                MessageBox.Show("تعذر الاتصال بقاعدة البيانات");
                return;
            }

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
