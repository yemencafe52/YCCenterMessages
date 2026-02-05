namespace AccessDBLayer
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    public class SocketCommanderLib
    {
        private readonly string connectionString;

        public SocketCommanderLib(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public int ExecuteNoneQuery(string sql)
        {
            int res = 0;
         
            try
            {
                List<byte> r = new List<byte>();
                if (new SocketCommander(connectionString, 5252).ExecuteRemoteCommand(new Packet(0, System.Text.Encoding.UTF8.GetBytes(sql)), ref r))
                {
                    if (r[1] == 1)
                    {
                        res = BitConverter.ToInt32(r.ToArray(), 2);
                    }
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
            return res;
        }

        public int ExecuteNoneQuery(string[] sql)
        {
            int res = 0;

            try
            {
                List<byte> r = new List<byte>();

                List<byte> r2 = new List<byte>();

                new ObjToBytes<string[]>(sql).GetBytes(ref r2);

                if (new SocketCommander(connectionString, 5252).ExecuteRemoteCommand(new Packet(2, r2.ToArray()), ref r))
                {
                    if (r[1] == 1)
                    {
                        res = BitConverter.ToInt32(r.ToArray(), 2);
                    }
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
            return res;
        }

        public int ExecuteQuery(string sql, ref DataTable dt)
        {
            int res = 0;
            try
            {
                List<byte> r = new List<byte>();
                if (new SocketCommander(connectionString, 5252).ExecuteRemoteCommand(new Packet(1, System.Text.Encoding.UTF8.GetBytes(sql)), ref r))
                {
                    if (r[1] == 1)
                    {
                        byte[] t = new byte[r.Count - 2];
                        Array.Copy(r.ToArray(), 2, t, 0, t.Length);

                        byte[] tempAR = new CZipLib().Unzip(t);
                        if (new BytesToObj<DataTable>(tempAR).GetObject(ref dt))
                        {
                            res = dt.Rows.Count;
                        }
                    }
                }
            }
            catch { }
            return res;
        }
    }
}
