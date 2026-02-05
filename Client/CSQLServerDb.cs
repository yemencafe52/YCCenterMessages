using System.Data;
using AccessDBLayer;

namespace YCClientMessages
{
    public class CSQLServerDb
    {
        private readonly string connectionString;

        public CSQLServerDb(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public int ExecuteNonQuery(string sql)
        {
            int res = 0;
            try
            {
                res = new SocketCommanderLib("127.0.0.1").ExecuteNoneQuery(sql);
            }
            catch { }
            return res;
        }

        public int ExecuteQuery(string sql,ref DataTable dt)
        {
            int res = 0;
            try
            {
                res = new SocketCommanderLib("127.0.0.1").ExecuteQuery(sql,ref dt);
            }
            catch { }
            return res;
        }
    }
}
