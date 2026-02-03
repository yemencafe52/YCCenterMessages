using System;
using System.Collections.Generic;
using System.Data;

namespace YCCenterMessages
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


        public bool ReadALL(out List<CUserInfo> users)
        {
            bool res = false;
            if (new CUserController(new CSQLServerDb(Config.ConnectionString)).ReadALL(out users))
            {
                res = true;
            }
            return res;
        }
    }
}
