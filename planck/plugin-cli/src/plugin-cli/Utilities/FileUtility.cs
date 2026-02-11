using System.Diagnostics;
using System.Reflection;

namespace Slb.Planck.Tools.PluginCli.Utilities;

public static class FileUtility
{
    public static string GetWorkingFolder()
    {
        Assembly assembly = typeof(Program).Assembly;
        var folder = Path.GetDirectoryName(assembly.Location);
        if (folder == null)
        {
            throw new PluginCliException("Unable to find current working folder");
        }
        return folder;
    }

    public static string GetCurrentVersion()
    {
        Assembly assembly = typeof(Program).Assembly;
        FileVersionInfo info = FileVersionInfo.GetVersionInfo(assembly.Location);
        string version = $"{info.ProductMajorPart}.{info.ProductMinorPart}.{info.ProductBuildPart}";
        return version;
    }

    public static void DeleteFile(string fileName)
    {
        if (File.Exists(fileName))
        {
            File.Delete(fileName);
        }
    }

    public static bool Injector(string filePath, string contentToReplace, string content)
    {
        if (File.Exists(filePath) && !string.IsNullOrEmpty(content))
        {
            try
            {
                var fileContent = File.ReadAllText(filePath);
                var rightFileContent = fileContent.Replace(contentToReplace, content);
                File.WriteAllText(filePath, rightFileContent);

                return true;
            }
            catch (Exception ex)
            {
                ConsoleLogger.Log($"Error To inject {content}: {ex.Message}");
            };
        }
        return false;
    }

    public static bool RenameFileName(string filePath, string newFileName)
    {
        if (File.Exists(filePath))
        {
            try
            {
                ConsoleLogger.Log($"Renaming {filePath}\n To\n {newFileName}");
                File.Move(filePath, newFileName);

                ConsoleLogger.LogSuccess("Done");
                return true;
            }
            catch (Exception ex)
            {
                ConsoleLogger.Log($"Error To rename file: {ex.Message}");
            };
        }
        return false;
    }

    public static void DeleteFolder(string folder)
    {
        System.IO.DirectoryInfo directory = new DirectoryInfo(folder);
        if (directory.Exists)
        {
            foreach (FileInfo file in directory.EnumerateFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in directory.EnumerateDirectories())
            {
                dir.Delete(true);
            }
            directory.Delete(true);
        }
    }

    public static string BuildAbsolutePath(string path)
    {
        if (!Path.IsPathRooted(path))
        {
            path = Path.GetFullPath(path);
        }
        return path;
    }
}
