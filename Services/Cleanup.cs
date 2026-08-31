using System;
using System.IO;
using System.Linq;

namespace UtilTool.Services
{
    public class Cleanup
    {
        public bool DryRun { get; set; }

        public void CleanAll()
        {
            try
            {
                CleanDirectory(Path.GetTempPath());
                var windir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                CleanDirectory(Path.Combine(windir, "Temp"));
                CleanDirectory(Path.Combine(windir, "Prefetch"));
            }
            catch
            {
            }
        }

        public void CleanDirectory(string path)
        {
            if (!Directory.Exists(path))
                return;

            try
            {
                var files = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories).ToList();
                foreach (var file in files)
                {
                    try
                    {
                        if (DryRun)
                        {
                            Console.WriteLine("[DryRun] " + file);
                            continue;
                        }
                        File.SetAttributes(file, FileAttributes.Normal);
                        File.Delete(file);
                    }
                    catch { }
                }

                var dirs = Directory.EnumerateDirectories(path, "*", SearchOption.TopDirectoryOnly).ToList();
                foreach (var dir in dirs)
                {
                    try
                    {
                        if (DryRun)
                        {
                            Console.WriteLine("[DryRun] " + dir);
                            continue;
                        }
                        Directory.Delete(dir, true);
                    }
                    catch { }
                }
            }
            catch { }
        }

        public long GetFreeSpace(string driveLetter)
        {
            try
            {
                var di = new DriveInfo(driveLetter);
                return di.AvailableFreeSpace;
            }
            catch
            {
                return -1;
            }
        }
    }
}
