using System;
using System.Collections.Generic;

namespace YCCenterMessages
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

  
        public bool ReadALL(out List<CMessageInfo> msgs)
        {
            bool res = false;
            cMessageController.ReadALL(out msgs);
            res = msgs.Count > 0 ? true : false;
            return res;
        }

        internal bool Delete(int v)
        {
            bool res = false;
            res = cMessageController.Delete(v);
            return res;
        }

        public bool ReadALL(int from, int to, out List<CMessageInfo> msgs)
        {
            bool res = false;
            res = cMessageController.ReadALL(from, to, out msgs);
            return res;
        }

        public bool MarkAsRead(int msgId)
        {
            return this.cMessageController.MarkAsRead(msgId);
        }

        public bool ReadUnRead(out List<CMessageInfo> msgs)
        {
            bool res = false;
            res = cMessageController.ReadUnRead(out msgs);
            res = msgs.Count > 0 ? true : false;
            return res;
        }

        public bool ReadUnRead(int from, int to, out List<CMessageInfo> msgs)
        {
            bool res = false;
            msgs = new List<CMessageInfo>();
            /******************************/
            res = cMessageController.ReadUnRead(from ,to ,out msgs);
            res = msgs.Count > 0 ? true : false;
            return res;
        }

        public bool GetMessageCount(out List<CMessagesCount> count)
        {
            bool res = false;
            cMessageController.GetMessageCount(out count);
            res = count.Count > 0 ? true : false;
            return res;
        }

        public bool GetUnReadMessageCount(out List<CMessagesCount> count)
        {
            bool res = false;
            cMessageController.GetUnReadMessageCount(out count);
            res = count.Count > 0 ? true : false;
            return res;
        }
    }
}
