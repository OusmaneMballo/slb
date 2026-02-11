
namespace Slb.Planck.Tools.PluginCli.Services;

public class LoggerService: ILoggerService
{
    public void Log(string message, ConsoleColor color = ConsoleColor.Gray)
    {
        var oldColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = oldColor;
    }

    public void LogError(string message) => Log(message, ConsoleColor.Red);
    public void LogWarning(string message) => Log(message, ConsoleColor.Yellow);
    public void LogSuccess(string message) => Log(message, ConsoleColor.Green);

    public void LogProcessOutput(string message)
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
}
