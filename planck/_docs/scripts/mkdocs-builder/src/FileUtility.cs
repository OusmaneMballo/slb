using System.IO;
using System.Reflection;

namespace Slb.Planck.MkDocsBuilder
{
    internal static class FileUtility
    {
        public static void CopyFile(string source, string destination)
        {
            File.Copy(source, destination, true);
        }

        public static void CopyFiles(string[] source, string destinationFolder)
        {
            foreach (string file in source)
            {
                var fileName= Path.GetFileName(file);
                var destinationFile = Path.Combine(destinationFolder, fileName);
                File.Copy(file, destinationFile, true);
            }
        }

        public static void CopyFilesRecursively(string sourcePath, string targetPath)
        {
            //Now Create all of the directories
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }

            //Copy all the files & Replaces any files with the same name
            foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
            }
        }

        /// <summary>
        /// Should only be called on a developer machine.
        /// on the CI/CD this info is provided as a program parameter
        /// </summary>
        /// <returns>The full path name for the //planck/_docs folder.</returns>
        public static string GetLocalRoot()
        {
            var fullPath = Assembly.GetExecutingAssembly().Location;
            if (!string.IsNullOrEmpty(fullPath))
            {
                const string root = "_docs";
                var index= fullPath.IndexOf(root);
                if (index >= 0)
                {
                    return fullPath.Substring(0, index+ root.Length);
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// build the full path name of the planck repository
        /// </summary>
        /// <param name="root">Should be the full path name for the //planck/_docs folder</param>
        /// <returns>the root folder of the repository aka //planck/</returns>
        public static string GetRepositoryRoot(string root)
        {
            if (!string.IsNullOrEmpty(root))
            {
                const string component = "_docs";
                var index = root.IndexOf(component);
                if (index >= 0)
                {
                    return root.Substring(0, index);
                }
            }

            return string.Empty;
        }
    }
}
