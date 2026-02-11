using Microsoft.Extensions.Configuration;

namespace PluginName.Repository.Data;

public static class SqLiteDataBase
{
    private static readonly string DirectoryPath = InitializeDirectory();
    private static readonly string Name = "PluginName.db";

    public static string GetFilePath(IConfiguration configuration)
    {
        var dataFolder = configuration["dataFolder"];
        return string.IsNullOrWhiteSpace(dataFolder) ? Path.Combine(DirectoryPath, Name) : Path.Combine(dataFolder, Name);
    }

    private static string InitializeDirectory() => new FileInfo(typeof(SqLiteDataBase).Assembly.Location).DirectoryName;
}
