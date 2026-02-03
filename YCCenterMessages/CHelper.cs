using System.Data;

namespace YCCenterMessages
{
    class CHelper
    {
        public static string GetUserName(int userNumber)
        {
            string res = string.Empty;
            if(userNumber == 0)
            {
                res = "الإدارة";
            }
            else
            {
                res = "العميل";
            }
            return res;
        }

        public static string GetUserName(string userNumber)
        {
            string res = string.Empty;
            if (userNumber == "0")
            {
                res = "الإدارة";
            }
            else
            {
                res = "العميل";
            }
            return res;
        }

        public static bool TestDB()
        {
            bool res = false ;
            CSQLServerDb cSQLServerDb = new CSQLServerDb(Config.ConnectionString);
            DataTable dt = new DataTable();
            cSQLServerDb.ExecuteQuery("select * from UserInfo", ref dt);
            res = dt.Rows.Count > 0 ? true : false;
            return res;
        }

    }
}
