using System.Data.SqlClient;
using System.Data;

namespace YCCenterMessages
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
                using (SqlConnection con = new SqlConnection(this.connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        res = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
            return res;
        }

        public int ExecuteQuery(string sql,ref DataTable dt)
        {
            int res = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(this.connectionString))
                {
                    con.Open();
                    using (SqlDataAdapter adp = new SqlDataAdapter(sql, con))
                    {
                        adp.Fill(dt);
                        res = dt.Rows.Count;
                    }
                }
            }
            catch { }
            return res;
        }
    }
}
