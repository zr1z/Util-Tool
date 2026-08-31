using System;

namespace UtilTool.Utils
{
    public static class ConsolePrompt
    {
        public static bool Confirm(string message, bool? defaultResponse = null)
        {
            if (defaultResponse.HasValue)
            {
                Console.WriteLine(message);
                Console.WriteLine(defaultResponse.Value ? "Y" : "N");
                return defaultResponse.Value;
            }
            Console.WriteLine(message);
            var key = Console.ReadKey(true);
            Console.WriteLine();
            return key.Key == ConsoleKey.Y;
        }
    }
}
