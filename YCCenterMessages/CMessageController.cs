namespace YCCenterMessages
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    public class CMessagesCount
    {
        private readonly int userNumber;
        private readonly int msgCount;

        public CMessagesCount(int userNumber, int msgCount)
        {
            this.userNumber = userNumber;
            this.msgCount = msgCount;
        }

        public int UserNumber => userNumber;

        public int Count => msgCount;
    }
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
            if (messagems is null)
            {
                messagems = new List<CMessageInfo>();
            }
        }

        private static List<CMessageInfo> messagems;

        private static int msgCounter = 0;
        public bool New(CMessageInfo cMessageInfo,out int msgID)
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
                messagems.Add(cMessageInfo);
                res = true;
            }

          
            return res;
        }

        public bool MarkAsRead(int msgId)
        {
            bool res = false;
            string sql = string.Format($"update MessageInfo set isRead=1 where msgId={msgId}");

            if (this.cSQLServerDb.ExecuteNonQuery(sql) > 0)
            {
                res = true;
            }

            return res;
        }

        public bool ReadALL(out List<CMessageInfo> msgs)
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
                "MessageInfo "  
                );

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

        internal bool Delete(int v)
        {
            bool res = false;
            string sql = string.Format($"delete from MessageInfo where msgId=${v}");

           
            if (this.cSQLServerDb.ExecuteNonQuery(sql) > 0)
            {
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

        public bool ReadUnRead(out List<CMessageInfo> msgs)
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
                "MessageInfo where (fromUserNumber !=0 ) and isRead=0");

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

        public bool ReadUnRead(int from, int to, out List<CMessageInfo> msgs)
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
                "MessageInfo where (fromUserNumber={0} or fromUserNumber={1})  and  (toUserNumber={1} or toUserNumber={0}) and isRead=0"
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

        public bool GetMessageCount(out List<CMessagesCount> count)
        {
            bool res = false;
            count = new List<CMessagesCount>();
            /**********************************/
            List<CMessageInfo> v1;
            if (ReadALL(out v1))
            {
                var v2 = v1.GroupBy(p => p.FromUserNumber);
                foreach (var item in v2)
                {
                    count.Add(new CMessagesCount(item.Key, item.Count()));
                }

                res = count.Count > 0 ? true : false;
            }
            return res;
        }

        public bool GetUnReadMessageCount(out List<CMessagesCount> count)
        {
            bool res = false;
            count = new List<CMessagesCount>();
            /**********************************/
            List<CMessageInfo> v1;
            if (ReadUnRead(out v1))
            {
                var v2 = v1.GroupBy(p => p.FromUserNumber);
                foreach (var item in v2)
                {
                    count.Add(new CMessagesCount(item.Key, item.Count()));
                }

                res = count.Count > 0 ? true : false;
            }
            return res;
        }
    }
}
