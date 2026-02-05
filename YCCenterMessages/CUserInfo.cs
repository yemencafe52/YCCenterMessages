using System;
using System.Collections.Generic;
using System.Data;

namespace YCCenterMessages
{
    public class CUserInfo
    {
        private readonly int userNumber;
        private readonly string userName;
        private readonly string userPassword;
        public CUserInfo(int userNumber, string userName, string userPassword)
        {
            this.userNumber = userNumber;
            this.userName = userName;
            this.userPassword = userPassword;
        }

        public int UserNumber => userNumber;

        public string UserName => userName;

        public string UserPassword => userPassword;
    }

    public class CUserController
    {
        private readonly CSQLServerDb cSQLServerDb;
        public CUserController(CSQLServerDb cSQLServerDb)
        {
            this.cSQLServerDb = cSQLServerDb;
        }

        public bool Login(string userName, string password)
        {
            bool res = false;
           
            string sql = string.Format("select  " +
                " " +
                "*" +
                " " +
                "from" +
                " " +
                $"UserInfo where userName=N'{userName}' and userPassword=N'{password}'");

            DataTable dt = new DataTable();
            if (this.cSQLServerDb.ExecuteQuery(sql, ref dt) > 0)
            {
                res = true;
            }

            return res;
        }

        public bool ReadALL(out List<CUserInfo> users)
        {
            bool res = false;
            users = new List<CUserInfo>();
            string sql = string.Format("select  " +
                " " +
                "*" +
                " " +
                " " +
                "from" +
                " " +
                "UserInfo where userNumber > 1 "
                );

            DataTable dt = new DataTable();
            if (this.cSQLServerDb.ExecuteQuery(sql, ref dt) > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    users.Add(new CUserInfo(
                        Convert.ToInt32(dt.Rows[i][0])
                        ,
                        Convert.ToString(dt.Rows[i][1])
                        ,
                        Convert.ToString(dt.Rows[i][1])
                        ));
                }
                res = true;
            }

            return res;
        }
    }
}
