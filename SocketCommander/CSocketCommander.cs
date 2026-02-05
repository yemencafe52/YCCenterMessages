
using System.Collections.Generic;
using System.Net.Sockets;
namespace AccessDBLayer
{

    using System;
    using System.IO;
    using System.Runtime.Serialization.Formatters.Binary;

    public class Packet
    {
        private byte cmd;
        private byte[] buffer;
        internal Packet(byte cmd, byte[] buffer)
        {
            this.cmd = cmd;
            this.buffer = new byte[buffer.Length];
            Array.Copy(buffer, 0, this.buffer, 0, buffer.Length);
        }

        internal Packet(byte[] ar)
        {
            this.cmd = ar[0];
            this.buffer = new byte[ar.Length - 1];
            Array.Copy(ar, 1, this.buffer, 0, buffer.Length);
        }

        internal Packet(byte cmd)
        {
            this.cmd = cmd;
            this.buffer = new byte[0];
        }

        internal byte Command
        {
            get
            {
                return this.cmd;
            }
        }

        internal byte[] Buffer
        {
            get
            {
                return this.buffer;
            }
        }

        internal byte[] ToBytes()
        {
            byte[] ar = new byte[this.buffer.Length + 1 + 4];
            byte[] ar2 = BitConverter.GetBytes(ar.Length);

            ar[0] = ar2[0];
            ar[1] = ar2[1];
            ar[2] = ar2[2];
            ar[3] = ar2[3];
            ar[4] = this.cmd;
            Array.Copy(this.buffer, 0, ar, 5, this.buffer.Length);

            return ar;
        }
    }

    public class SocketCommander
    {

        private string ip;
        private int port;


        public SocketCommander(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        public delegate void OnError(Exception exception);
        public static event OnError Error;

        public bool ExecuteRemoteCommand(Packet packet, ref List<byte> ar)
        {
            bool res = false;

            using (Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                try
                {
                    s.ReceiveTimeout = 60000;
                    s.SendTimeout = 60000;

                    s.Connect(this.ip, this.port);

                    s.Send(packet.ToBytes(),SocketFlags.Partial);

                    
                    byte[] buffer = new byte[1024 * 8];
                    int len = 0;

                    while ((len = s.Receive(buffer)) > 0)
                    {
                        byte[] tmp = new byte[len];
                        Array.Copy(buffer, 0, tmp, 0, len);
                        ar.AddRange(tmp);
                    }

                    s.Close();

                    if (ar.Count > 0)
                    {
                        res = true;
                    }
                }
                catch (Exception ex)
                {
                    Error?.Invoke(ex);
                    Console.Write(ex.Message);
                }
            }

            return res;
        }
    }

    public class ObjToBytes<T>
    {
        private readonly T obj;
        public ObjToBytes(T obj)
        {
            this.obj = obj;
        }

        public bool GetBytes(ref List<byte> r)
        {
            bool res = false;

            try
            {
                System.Runtime.Serialization.Formatters.Binary.BinaryFormatter binaryFormatter = new BinaryFormatter();
                using (MemoryStream ms = new MemoryStream())
                {
                    binaryFormatter.Serialize(ms, obj);
                    r.AddRange(ms.ToArray());
                    res = true;
                }
            }

            catch { }

            return res;
        }
    }


    public class BytesToObj<T>
    {
        private readonly byte[] obj;
        public BytesToObj(byte[] obj)
        {
            this.obj = obj;
        }

        public bool GetObject(ref T r)
        {
            bool res = false;

            try
            {
                System.Runtime.Serialization.Formatters.Binary.BinaryFormatter binaryFormatter = new BinaryFormatter();
                using (MemoryStream ms = new MemoryStream(this.obj))
                {
                    r = (T)binaryFormatter.Deserialize(ms);
                    res = true;
                }
            }

            catch (Exception ex) { Console.Write(ex.Message); }

            return res;
        }
    }
}
