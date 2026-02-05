namespace YCClientMessages
{
    using AccessDBLayer;
    using System;
    using System.Collections.Generic;
    using System.Data;
   
    public class CMessageInfo
    {
        private readonly int msgId;
        private readonly int fromUserNumber;
        private readonly int toUserNumber;
        private readonly string msg;
        private readonly DateTime msgDate;
        private readonly bool isRead;

        public CMessageInfo(int msgId, int fromUserNumber, int toUserNumber, string msg, DateTime msgDate, bool isRead)
        {
            this.msgId = msgId;
                this.fromUserNumber = fromUserNumber;
            this.toUserNumber = toUserNumber;
            this.msg = msg;
            this.msgDate = msgDate;
            this.isRead = isRead;
        }

        public int MsgId => msgId;

        public int FromUserNumber => fromUserNumber;

        public int ToUserNumber => toUserNumber;

        public string Msg => msg;

        public DateTime MsgDate => msgDate;

        public bool IsRead => isRead;
    }

    public class CMessageController
    {
        private readonly CSQLServerDb cSQLServerDb;
        public CMessageController(CSQLServerDb cSQLServerDb)
        {
            this.cSQLServerDb = cSQLServerDb;
        }

        public bool New(CMessageInfo cMessageInfo, out int msgID)
        {
            bool res = false;
            msgID = 0;
            //////////
            string sql = string.Format("INSERT INTO MessageInfo " +
                "(" +
                    "fromUserNumber" +
                    "," +
                    "toUserNumber" +
                    "," +
                    "msg" +
                    "," +
                    "msgDate" +
                    "," +
                    "isRead" +
                ")" +
                " " +
                "OUTPUT INSERTED.msgId" +
                " " +
                "VALUES" +
                " " +
                "(" +
                    $"{cMessageInfo.FromUserNumber}" +
                    "," +
                    $"{cMessageInfo.ToUserNumber}" +
                    "," +
                    $"N'{cMessageInfo.Msg}'" +
                    "," +
                    $"'{cMessageInfo.MsgDate.ToString("yyyy-MM-dd hh:mm:ss")}'" +
                    "," +
                    $"{Convert.ToByte(cMessageInfo.IsRead)}" +
                ")"
                );

            DataTable dt = new DataTable();
            if (this.cSQLServerDb.ExecuteQuery(sql, ref dt) > 0)
            {
                msgID = Convert.ToInt32(dt.Rows[0][0]);
                res = true;
            }


            return res;
        }


        public bool ReadALL(int from, int to, out List<CMessageInfo> msgs)
        {
            bool res = false;
            msgs = new List<CMessageInfo>();
            string sql = string.Format("select  " +
                " " +
                   "msgId" +
                    "," +
                    "fromUserNumber" +
                    "," +
                    "toUserNumber" +
                    "," +
                    "msg" +
                    "," +
                    "msgDate" +
                    "," +
                    "isRead" +
                " " +
                " " +
                "from" +
                " " +
                "MessageInfo where (fromUserNumber={0} or fromUserNumber={1})  and  (toUserNumber={1} or toUserNumber={0}) "
                ,
                new object[]
                {
                    from
                    ,
                    to
                });

            DataTable dt = new DataTable();
            if (this.cSQLServerDb.ExecuteQuery(sql, ref dt) > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    msgs.Add(new CMessageInfo(
                        Convert.ToInt32(dt.Rows[i]["msgId"])
                        ,
                        Convert.ToInt32(dt.Rows[i]["fromUserNumber"])
                        ,
                        Convert.ToInt32(dt.Rows[i]["toUserNumber"])
                        ,
                        Convert.ToString(dt.Rows[i]["msg"])
                        ,
                        Convert.ToDateTime(dt.Rows[i]["msgDate"])
                        ,
                        Convert.ToBoolean(dt.Rows[i]["isRead"])
                        ));
                }
                res = true;
            }

            return res;
        }
    }
}
