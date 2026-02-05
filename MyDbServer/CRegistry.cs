namespace MyDBServer
{
    using Microsoft.Win32;
    class CRegistry
    {
        static internal bool StartUpWithWindows()
        {
            bool res = false;
            try
            {
                RegistryKey key;
                key = Registry.LocalMachine.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run\", RegistryKeyPermissionCheck.ReadWriteSubTree, RegistryOptions.None);
                if (key != null)
                {
                    key.SetValue("MyDBServer", System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                    key.Close();
                    res = true;
                }

                res = true;
            }
            catch
            {
            }

            return res;
        }
    }
}
