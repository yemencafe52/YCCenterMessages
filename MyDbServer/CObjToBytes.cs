using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace MyDBServer
{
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
                using(MemoryStream ms = new MemoryStream())
                {
                    binaryFormatter.Serialize(ms,obj);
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

            catch { }

            return res;
        }
    }
}
