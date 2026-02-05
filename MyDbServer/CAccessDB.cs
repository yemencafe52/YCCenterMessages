namespace MyDBServer
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;

    public class AccessDB
    {
        private readonly string connectionString;
        private static readonly object ojb = new object();
        public AccessDB(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public int ExecuteNoneQuery(string Sql)
        {
            lock (ojb)
            {
                int res = 0;
                try
                {

                    using (SqlConnection con = new SqlConnection(this.connectionString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(Sql, con);
                        res = cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {

                    try
                    {
                        if (!(System.IO.Directory.Exists(Config.DbErrorPath)))
                        {
                            System.IO.Directory.CreateDirectory(Config.DbErrorPath);
                        }

                        string errDetials = e.HResult + "\r\n" + e.Message;

                        string filePath = Config.DbErrorPath + $"\\DbErr@{DateTime.Now.ToString("yyyyMMddHHmmss_")}" + System.Environment.TickCount.ToString() + ".txt";
                        System.IO.File.AppendAllText(
                            filePath
                            ,
                            errDetials
                            ,
                            System.Text.Encoding.UTF8
                            );
                    }
                    catch { }

                }

                return res;
            }
        }

        public int ExecuteNoneQuery(string[] Sql)
        {
            lock (ojb)
            {
                int res = 0;
                try
                {

                    using (SqlConnection con = new SqlConnection(this.connectionString))
                    {
                        con.Open();
                        using (SqlTransaction t = con.BeginTransaction())
                        {
                            foreach (var s in Sql)
                            {
                                using (SqlCommand cmd = new SqlCommand(s, con))
                                {
                                    cmd.Transaction = t;
                                    res += cmd.ExecuteNonQuery();
                                }
                            }

                            t.Commit();
                        }
                    }
                }
                catch (Exception e)
                {
                    res = 0;

                    try
                    {
                        if (!(System.IO.Directory.Exists(Config.DbErrorPath)))
                        {
                            System.IO.Directory.CreateDirectory(Config.DbErrorPath);
                        }

                        string errDetials = e.HResult + "\r\n" + e.Message;

                        string filePath = Config.DbErrorPath + $"\\DbErr@{DateTime.Now.ToString("yyyyMMddHHmmss_")}" + System.Environment.TickCount.ToString() + ".txt";
                        System.IO.File.AppendAllText(
                            filePath
                            ,
                            errDetials
                            ,
                            System.Text.Encoding.UTF8
                            );
                    }
                    catch { }

                }

                return res;
            }
        }

        public bool ExecuteQuery(string Sql,ref List<byte> bytes)
        {
            lock (ojb)
            {
                bool res = false;

                try
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter adp = new SqlDataAdapter(Sql, new SqlConnection(this.connectionString)))
                    {
                        adp.Fill(dt);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        ObjToBytes<DataTable> o = new ObjToBytes<DataTable>(dt);
                        List<byte> ar = new List<byte>();

                        if (o.GetBytes(ref ar))
                        {
                            bytes.AddRange(new CZipLib().Zip(ar.ToArray()));
                        }

                        res = bytes.Count > 0 ? true : false;
                    }
                }
                catch (Exception e)
                {
                    try
                    {
                        if (!(System.IO.Directory.Exists(Config.DbErrorPath)))
                        {
                            System.IO.Directory.CreateDirectory(Config.DbErrorPath);
                        }

                        string errDetials = e.HResult + "\r\n" + e.Message;

                        string filePath = Config.DbErrorPath + $"\\DbErr@{DateTime.Now.ToString("yyyyMMddHHmmss_")}" + System.Environment.TickCount.ToString() + ".txt";
                        System.IO.File.AppendAllText(
                            filePath
                            ,
                            errDetials
                            ,
                            System.Text.Encoding.UTF8
                            );
                    }
                    catch { }

                }
                return res;
            }
        }
    }
}
