using AccessDBLayer;
using System;
using System.Collections.Generic;
using System.Data;

namespace YCClientMessages
{
    public class CUserService
    {
        public bool Login(string userName, string password)
        {
            bool res = false;

            if (new CUserController(new CSQLServerDb(Config.ConnectionString)).Login(userName, password))
            {
                res = true;
            }

            return res;
        }
    }
}
