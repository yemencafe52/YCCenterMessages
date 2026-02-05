namespace YCCenterMessages
{
    public class Config
    {
        private static string dataBasePath = System.IO.Directory.GetCurrentDirectory() + "\\database\\mdb.mdf";
        //private static string connectionString = $"Server=(localdb)\\v11.0;Integrated Security=true;AttachDbFileName={dataBasePath};";
        private static string connectionString = GetDNS(); //$"Server=(localdb)\\v11.0;Integrated Security=true;Initial Catalog=mdb;";
        /**************************************/
        public static string ConnectionString => connectionString;
        public static string DataBasePath => dataBasePath;

        public static string GetDNS()
        {
            string res = "127.0.0.1";
            try
            {
                string filePath = System.IO.Directory.GetCurrentDirectory() + "\\dns.inf";
                if (System.IO.File.Exists(filePath))
                {
                    res = System.IO.File.ReadAllText(filePath);
                }
            }
            catch { }
            return res;
        }
    }

}
