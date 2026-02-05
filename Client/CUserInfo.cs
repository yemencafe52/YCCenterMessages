using System.Data;
using YCClientMessages;

namespace YCClientMessages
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
    }
}
