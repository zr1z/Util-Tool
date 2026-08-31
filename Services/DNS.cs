using System;
using System.Diagnostics;

namespace UtilTool.Services
{
    public class Dns
    {
        public bool LastFlushSucceeded { get; private set; }
        public bool LastRegisterSucceeded { get; private set; }

        public void FlushDns()
        {
            LastFlushSucceeded = RunCommand("ipconfig", "/flushdns");
        }

        public void RegisterDns()
        {
            LastRegisterSucceeded = RunCommand("ipconfig", "/registerdns");
        }

        private bool RunCommand(string fileName, string args)
        {
            try
            {
                var psi = new ProcessStartInfo(fileName, args) { CreateNoWindow = true, UseShellExecute = false };
                var p = Process.Start(psi);
                p?.WaitForExit(10000);
                return p != null && p.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
