using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace MyDBServer
{
    class StartUP
    {
        static Mutex s_Mutex;
        internal void Run()
        {
            try
            {
                Calendar defaultCalendar = CultureInfo.CurrentCulture.Calendar;

                if (!(defaultCalendar is GregorianCalendar))
                {
                    MessageBox.Show("يجب ضبط تقويم نظام ويندوز كـ تقويم ميلادي (أنجليزي).", "MyDBServer", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                    return;
                }

                if (Helper.IsNTAdmin(0, 0) == false)
                {
                    MessageBox.Show("يجب تشغيل النظام تحت إمتيازات حساب مسؤول Administrator", "MyDBServer", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                    return;
                }

                bool instantiated;

                s_Mutex = new Mutex(false, "Local\\MyDBServer{F6F214AB-569D-41B2-9F30-8DD5E5AC9AE1}", out instantiated);
                if (!instantiated)
                {
                    MessageBox.Show("النظام يعمل حالياً", "MyDBServer", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                    return;
                }

                //if (!(File.Exists(Config.DbPath)))
                //{
                //    MessageBox.Show("تعذر العثور على قاعدة البيانات .", "MyDBServer", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                //    return;
                //}

                if (!Helper.CheckDateBase())
                {

                    MessageBox.Show("تعذر الإتصال بقاعدة البيانات .", "MyDBServer", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                    return;
                }


                if (!CRegistry.StartUpWithWindows())
                {
                    MessageBox.Show("  تعذر التهيئة لبدأ الشتغيل .", "MyDBServer", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                    return;
                }


                Server s = new Server();
                if (!s.Start())
                {
                    MessageBox.Show(" تعذر التنصت .", "MyDBServer", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                    return;
                }

                while (s.IsRunning)
                {
                    Thread.Sleep(15000);
                    string sql = "select count(*) from UserInfo";
                    /********************************************/
                    List<byte> r = new List<byte>();
                    new AccessDB(Config.ConnectionString).ExecuteQuery(sql,ref r);
                }
            }

            catch(Exception ex)
            {
                MessageBox.Show("حدث خطأ غير متوقع . \r\n" + ex.Message, "MyDBServer", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Stop, System.Windows.Forms.MessageBoxDefaultButton.Button1, System.Windows.Forms.MessageBoxOptions.RtlReading);
                return;
            }
        }
    }
}
