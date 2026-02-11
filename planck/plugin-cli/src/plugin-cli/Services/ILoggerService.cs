namespace Slb.Planck.Tools.PluginCli.Services;

public interface ILoggerService
{
    void Log(string message, ConsoleColor color = ConsoleColor.Gray);

    /// <summary>
    /// Log failed
    /// </summary>
    void LogError(string message);

    /// <summary>
    /// Log warning
    /// </summary>
    void LogWarning(string message);

    /// <summary>
    /// Log succeed
    /// </summary>
    void LogSuccess(string message);

    void LogProcessOutput(string message);
}
