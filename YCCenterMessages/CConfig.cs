namespace YCCenterMessages
{
    public class Config
    {
        private static string dataBasePath = System.IO.Directory.GetCurrentDirectory() + "\\database\\mdb.mdf";
        //private static string connectionString = $"Server=(localdb)\\v11.0;Integrated Security=true;AttachDbFileName={dataBasePath};";
        private static string connectionString = $"Server=(localdb)\\v11.0;Integrated Security=true;Initial Catalog=mdb;";
        /**************************************/
        public static string ConnectionString => connectionString;
        public static string DataBasePath => dataBasePath;
    }
}
