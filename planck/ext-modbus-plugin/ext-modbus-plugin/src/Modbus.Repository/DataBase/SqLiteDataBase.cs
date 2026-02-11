using Microsoft.Extensions.Configuration;

namespace Modbus.Repository.DataBase;

/// <summary>
/// initialize the location of the database
/// </summary>
public static class SqLiteDataBase
{
    private static readonly string DirectoryPath = InitializeDirectory();
    private static readonly string Name = "modbus.db";

    /// <summary>
    /// return the full path name of the DB
    /// </summary>
    public static string GetFilePath(IConfiguration configuration)
    {
        var dataFolder = configuration["dataFolder"];
        return string.IsNullOrWhiteSpace(dataFolder) ? Path.Combine(DirectoryPath, Name) : Path.Combine(dataFolder, Name);
    }

    private static string InitializeDirectory()
    {
        return new FileInfo(typeof(SqLiteDataBase).Assembly.Location).DirectoryName!;
    }
}
