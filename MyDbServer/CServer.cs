namespace MyDBServer
{
    using System;
    using System.Net.Sockets;
    using System.Net;
    
    public class Server
    {
        private const int port = 5252;
        private bool isRunning;
        private Socket s = null;
        public bool Start()
        {
            bool res = false;
            try
            {
                Stop();
                s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                s.Bind(new IPEndPoint(IPAddress.Parse("0.0.0.0"),port));
                s.Listen(-1);
                s.BeginAccept(new AsyncCallback(OnAccept), null);
                isRunning = true;
                res = true;
            }
            catch { }
            return res;
        }

        private void OnAccept(IAsyncResult ar)
        {       
            try
            {
                Socket client = this.s.EndAccept(ar);

                client.ReceiveTimeout = 60000;
                client.SendTimeout = 60000;

                this.s.BeginAccept(new AsyncCallback(OnAccept), null);
                {
                    new RequestProcessing().Process(client);
                }
                
            }
            catch { if (isRunning) { Start(); } }
        }

        public bool Stop()
        {
            bool res = false;
          
            if(!(this.s is null))
            {
                this.s.Close();
                this.isRunning = false;
                res = true;
            }

            return res;
        }

        public bool IsRunning
        {
            get
            {
                return this.isRunning;
            }
        }
    }
}
