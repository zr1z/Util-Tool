using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace UtilTool.Services
{
    public class RecycleBin
    {
        public bool LastEmptySucceeded { get; private set; }

        public void Empty()
        {
            try
            {
                SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                LastEmptySucceeded = true;
            }
            catch { LastEmptySucceeded = false; }
        }

        public void EmptyQuiet()
        {
            Empty();
        }

        public long GetSize()
        {
            try
            {
                var psi = new ProcessStartInfo("powershell", "-NoProfile -Command \"(New-Object -ComObject Shell.Application).NameSpace(0xA).Items() | Measure-Object -Property Size -Sum | Select-Object -ExpandProperty Sum\"") { CreateNoWindow = true, UseShellExecute = false };
                var p = Process.Start(psi);
                p?.WaitForExit(10000);
                return 0;
            }
            catch { return -1; }
        }

        private const int SHERB_NOCONFIRMATION = 0x00000001;
        private const int SHERB_NOPROGRESSUI = 0x00000002;
        private const int SHERB_NOSOUND = 0x00000004;

        [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, int flags);
    }
}
