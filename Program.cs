using System;
using UtilTool.Services;
using UtilTool.Utils;

var cleaner = new Cleanup();
var dns = new Dns();
var recycle = new RecycleBin();

if (!ConsolePrompt.Confirm("Do you want to delete all temporary files? (Y/N)"))
{
    Console.WriteLine("Operation canceled by the user.");
    return;
}

Console.WriteLine("Cleaning temporary files... Please wait...");
cleaner.CleanAll();
Console.WriteLine("Temporary files cleaned successfully!");

if (ConsolePrompt.Confirm("Do you want to flush the DNS cache? (Y/N)"))
{
    Console.WriteLine("Flushing DNS Cache... Please wait...");
    dns.FlushDns();
    Console.WriteLine("DNS Cache flushed successfully!");
}
else
{
    Console.WriteLine("DNS Cache flush skipped.");
}

if (ConsolePrompt.Confirm("Do you want to empty the Recycle Bin? (Y/N)"))
{
    Console.WriteLine("Emptying Recycle Bin... Please wait...");
    recycle.Empty();
    Console.WriteLine("Recycle Bin emptied.");
}
else
{
    Console.WriteLine("Recycle Bin skipped.");
}

Console.WriteLine("Summary of Actions:");
Console.WriteLine("- Temporary files deleted: Yes");
Console.WriteLine("- DNS Cache flushed: " + (dns.LastFlushSucceeded ? "Yes" : "No"));
Console.WriteLine("- Recycle Bin emptied: " + (recycle.LastEmptySucceeded ? "Yes" : "No"));

Console.WriteLine("Press any key to exit...");
Console.ReadKey();
