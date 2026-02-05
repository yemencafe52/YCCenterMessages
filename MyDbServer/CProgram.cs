using System;
using System.Globalization;
using System.Windows.Forms;

namespace MyDBServer
{
    class CProgram
    {
        [STAThread]
        static void Main(string[] args)
        {
            Calendar defaultCalendar = CultureInfo.CurrentCulture.Calendar;

            if (!(defaultCalendar is GregorianCalendar))
            {
                MessageBox.Show("يجب ضبط تقويم نظام ويندوز كـ تقويم ميلادي (أنجليزي).", " ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                return;
            }

            new StartUP().Run();
        }
    }
}
