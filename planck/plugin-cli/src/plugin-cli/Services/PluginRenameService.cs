using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Services
{
    public class PluginRenameService : IPluginRenameService
    {

        public void RenameAllFilesContent(string pluginPath, string oldName, string newName)
        {
            if (!Directory.Exists(pluginPath)) throw new PluginCliException($"Unable to find {pluginPath} path");

            var OldName = FirstLetterToUpper(oldName);
            var NewName = FirstLetterToUpper(newName);
            var files = GetFiles(pluginPath, $"**.**");

            foreach (var file in files)
            {
                FileUtility.Injector(file, oldName, newName);
                FileUtility.Injector(file, OldName, NewName);
            }
        }

        public void RenameDirectory(string pluginPath, string oldName, string newName)
        {
            var directories = Directory.GetDirectories(pluginPath, $"*{oldName}*", SearchOption.AllDirectories).OrderByDescending(d => d.Length).ToList();
            var OldName = FirstLetterToUpper(oldName);
            var NewName = FirstLetterToUpper(newName);
            var newDir = string.Empty;
            foreach (var dir in directories)
            {
                if (dir.Contains(OldName) && string.IsNullOrEmpty(newDir))
                {
                    newDir = dir.Replace(OldName, NewName);
                    newDir = newDir.Split("\\")[newDir.Split("\\").Length -1];
                }
                if (dir.Contains(oldName) && string.IsNullOrEmpty(newDir))
                {
                    newDir = dir.Replace(oldName, newName);
                    newDir = newDir.Split("\\")[newDir.Split("\\").Length - 1];
                }

                Microsoft.VisualBasic.FileIO.FileSystem.RenameDirectory(dir, newDir);
                newDir = string.Empty;
            }
        }
        public void RenameFiles(string pluginPath, string oldName, string newName)
        {
            if (!Directory.Exists(pluginPath)) throw new PluginCliException($"Unable to find {pluginPath} path");

            var OldName = FirstLetterToUpper(oldName);
            var NewName = FirstLetterToUpper(newName);
            var files = GetFiles(pluginPath, $"*{oldName}*.**");

            foreach (var file in files)
            {
                var fileDirectory = file.Substring(0, (file.Length - file.Split('\\')[file.Split('\\').Length - 1].Length));
                var filename = (file.Split('\\')[file.Split('\\').Length - 1]);
                var newFileName = string.Empty;

                if (filename.Contains(OldName))
                {
                    newFileName = Path.Combine(fileDirectory, filename.Replace(OldName, NewName));
                }
                if (filename.Contains(oldName))
                {
                    newFileName = Path.Combine(fileDirectory, filename.Replace(oldName, newName));
                }

                FileUtility.RenameFileName(file, newFileName);
            }
 
            EditSolutionFile(pluginPath, oldName, newName);
        }

        private static string FirstLetterToUpper(string name)
        {
           return char.ToUpper(name[0]) + name.Substring(1);

        }

        private static string[] GetFiles(string filesPath, string filter)
        {
            var files = Directory.GetFiles(filesPath, filter, SearchOption.AllDirectories)
                .Where(d => !(d.Contains("bin", StringComparison.OrdinalIgnoreCase)) &&
                            !(d.Contains("obj", StringComparison.OrdinalIgnoreCase)) &&
                            !(d.Contains("node_modules", StringComparison.OrdinalIgnoreCase)) &&
                            !(d.Contains(".vs", StringComparison.OrdinalIgnoreCase)) &&
                            !(d.Contains(".angular", StringComparison.OrdinalIgnoreCase))
                       ).ToArray();

            return files;
        }

        private static void EditSolutionFile(string solutionFilePath, string oldName, string newName)
        {
            var slnFile = GetFiles(solutionFilePath, $"**.sln")[0];
            var OldName = FirstLetterToUpper(oldName);
            var NewName = FirstLetterToUpper(newName);

            if (slnFile.Contains(OldName))
            {
                FileUtility.Injector(slnFile, OldName, NewName);
            }
            if (slnFile.Contains(oldName))
            {
                FileUtility.Injector(slnFile, oldName, newName);
            }
        }
    }
}
