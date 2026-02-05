using System;

namespace MyDBServer
{
    class Packet
    {
        private byte cmd;
        private byte[] buffer;
        internal Packet(byte cmd,byte[] buffer)
        {
            this.cmd = cmd;
            this.buffer = new byte[buffer.Length];
            Array.Copy(buffer, 0, this.buffer, 0, buffer.Length);
        }

        internal Packet(byte[] ar)
        {
            this.cmd = ar[0];
            this.buffer = new byte[ar.Length-1];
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
            byte[] ar = new byte[this.buffer.Length + 1];

            ar[0] = this.cmd;
            Array.Copy(this.buffer, 0, ar, 1, this.buffer.Length);

            return ar;
        }
    }
}
