using System;
using System.Windows.Forms;

namespace MyDBServer
{
    public static class Config
    {
        private static string dataBasePath = System.IO.Directory.GetCurrentDirectory() + "\\database\\mdb.mdf";
        private static string connectionString = @"Data Source=(localdb)\v11.0;Initial Catalog = mdb; Integrated Security = True";
        //private static string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=" + dbPath + ";Persist Security Info=True;Connect Timeout=30;";
        internal static string DbPath { get => dataBasePath; }
        internal static string ConnectionString { get => connectionString;}


        private static string logPath = Application.StartupPath + @"\Log";
        private static string dbErrorPath = Application.StartupPath + @"\DatabaseError";

        internal static string GetLogPath
        {
            get
            {
                return logPath;
            }
        }

        internal static string DbErrorPath { get => dbErrorPath; }
    }
}
