
namespace Slb.Planck.Tools.PluginCli.Utilities
{
    public static class ConsoleLogger
    {
        public static void LogProcessOutput(string message)
        {
            var lines = message.Split('\n');
            foreach (var line in lines)
            {
                if (line.StartsWith("[Error]"))
                {
                    Log(line, ConsoleColor.DarkRed);
                }
                else
                {
                    Log(line);
                }

            }
        }

        /// <summary>
        /// Log failed
        /// </summary>
        public static void LogError(string message) => Log(message, ConsoleColor.Red);
        /// <summary>
        /// Log warning
        /// </summary>
        public static void LogWarning(string message) => Log(message, ConsoleColor.Yellow);
        /// <summary>
        /// Log succeed
        /// </summary>
        public static void LogSuccess(string message) => Log(message, ConsoleColor.Green);

        public static void Log(string message, ConsoleColor color = ConsoleColor.Gray)
        {
            var oldColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = oldColor;
        }
    }
}
