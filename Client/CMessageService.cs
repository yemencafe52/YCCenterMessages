using AccessDBLayer;
using System;
using System.Collections.Generic;

namespace YCClientMessages
{
    public class CMessageService
    {
        private readonly CMessageController cMessageController;
        public CMessageService()
        {
            cMessageController = new CMessageController(new CSQLServerDb(Config.ConnectionString));
        }
        public bool New(CMessageInfo cMessageInfo, out int msgID)
        {
            bool res = false;
            res = cMessageController.New(cMessageInfo, out msgID);
            return res;
        }

     
        public bool ReadALL(int from, int to, out List<CMessageInfo> msgs)
        {
            bool res = false;
            res = cMessageController.ReadALL(from, to, out msgs);
            return res;
        }
    }
}
