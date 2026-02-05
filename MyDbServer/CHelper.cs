using System;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using System.Diagnostics;


namespace MyDBServer
{
    static internal class Helper
    {
        [DllImport("advpack.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static internal extern bool IsNTAdmin(int dwReserved, int lpdwReserved);
        static internal bool CheckDateBase()
        {
            bool res = false;
            try
            {

                SqlConnection con = new SqlConnection(Config.ConnectionString);
                con.Open();
                con.Close();
                res = true;
            }
            catch(Exception e)
            {
                Debug.Print(e.Message);
            }

            return res;
        }
        static internal bool CheckServer()
        {
            bool res = false;
            try
            {
                string constring = @"Data Source=(LocalDB)\v11.0;Connect Timeout=60";
                SqlConnection con = new SqlConnection(constring);
                con.Open();
                con.Close();
                res = true;

            }
            catch
            {
            }

            return res;

        }
      
    }
}
