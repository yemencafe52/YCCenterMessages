using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace MyDBServer
{
    class RequestProcessing
    {
        internal void Process(Socket dc)
        {
            try
            {
                List<byte> t = new List<byte>();

                byte[] buffer = new byte[4];
                int len = 0;


                len = dc.Receive(buffer);
                int size = BitConverter.ToInt32(buffer,0);

                buffer = new byte[1024*8];

                while (size > t.Count + 4)
                {
                    len = dc.Receive(buffer);
                    byte[] ar00 = new byte[len];
                    Array.Copy(buffer, 0, ar00, 0, len);
                    t.AddRange(ar00);
                }

                buffer = t.ToArray();
                len = buffer.Length;

                if (len > 0)
                {
                    byte[] tmp = new byte[len];
                    Array.Copy(buffer, 0, tmp, 0, len);
                    Packet packet = new Packet(tmp);

                    switch (packet.Command)
                    {
                        case 0:
                            {
                                List<byte> res = new List<byte>();

                                string sql =  (System.Text.Encoding.UTF8.GetString(packet.Buffer));
                                //string sql = new CSQLBuilder(System.Text.Encoding.UTF8.GetString(packet.Buffer)).Build();
                                var c = new AccessDB(Config.ConnectionString).ExecuteNoneQuery(sql);
                                if (c > 0)
                                {
                                    res.Insert(0, 1);
                                    res.AddRange(BitConverter.GetBytes(c));
                                }
                                else
                                {
                                    res.Insert(0, 0);
                                }

                                dc.Send(new Packet(0, res.ToArray()).ToBytes());

                            }
                            break;
                            

                        case 1: {
                                List<byte> res = new List<byte>();
                                string sql = (System.Text.Encoding.UTF8.GetString(packet.Buffer));
                                //string sql = new CSQLBuilder(System.Text.Encoding.UTF8.GetString(packet.Buffer)).Build();
                                if (new AccessDB(Config.ConnectionString).ExecuteQuery(sql, ref res))
                                {
                                    res.Insert(0, 1);
                                }
                                else
                                {
                                    res.Insert(0, 0);
                                }

                                dc.Send(new Packet(1, res.ToArray()).ToBytes());
                                break; }

                        

                        case 3: { break; }

                        case 4: { break; }

                        case 5: { break; }

                        case 6: { break; }

                        case 7: { break; }
                    }
                }

                dc.Close();
            }
            catch { }
        }
    }
}
