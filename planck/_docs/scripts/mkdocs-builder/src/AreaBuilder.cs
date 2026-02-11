using System;
using System.Collections.Generic;
using System.IO;

using Slb.Planck.MkDocsBuilder.Objects;

namespace Slb.Planck.MkDocsBuilder
{
    internal class AreaBuilder
    {
        private string _root;
        private Logger _logger;

        public AreaBuilder(string root, Logger logger)
        {
            _root = root;
            _logger = logger;
        }

        public void Prepare()
        {
            try
            {
                Console.WriteLine($"##[debug]Preparing mkdocs project in {_root}");

                var buildFolder = Path.Combine(_root, "build");
                CreateFolders(buildFolder);

                CopyArticlesFiles();
                CopyFrontendFiles();
                CopyAssetsFiles();
                CopyIndexFile();

                var apiLinks = CreateApisFile();
                CreateMkdocsProjectFile(apiLinks);

                Console.WriteLine("##[debug]mkdocs project ready");
            }
            catch (Exception err)
            {
                _logger.AddError($"mkdocs project preparation failed: {err.Message}");
            }
        }


        private void CreateFolders(string root)
        {
            Console.WriteLine($"##[debug]Create area: {root}");
            if (Directory.Exists(root))
            {
                Console.WriteLine("##[debug]area already exist. Destroy it.");
                Directory.Delete(root, true);
            }
            Directory.CreateDirectory(root);
        }

        private void CopyArticlesFiles()
        {
            Console.WriteLine("##[debug]Add articles files");
            var source = Path.Combine(_root, "src\\articles");
            var destination = Path.Combine(_root, "build\\src\\articles");
            CreateFolders(destination);
            FileUtility.CopyFilesRecursively(source, destination);
        }

        private void CopyFrontendFiles()
        {
            Console.WriteLine("##[debug]Add frontend files");
            var source = Path.Combine(_root, "src\\frontend");
            var destination = Path.Combine(_root, "build\\src\\frontend");
            CreateFolders(destination);
            FileUtility.CopyFilesRecursively(source, destination);
        }

        private void CopyAssetsFiles()
        {
            Console.WriteLine("##[debug]Add assets files");
            var source = Path.Combine(_root, "src\\assets");
            var destination = Path.Combine(_root, "build\\src\\assets");
            CreateFolders(destination);
            FileUtility.CopyFilesRecursively(source, destination);
        }

        private void CopyIndexFile()
        {
            Console.WriteLine("##[debug]Copy index file");
            var source = Path.Combine(_root, "src\\index.md");
            var destination = Path.Combine(_root, "build\\src\\index.md");
            FileUtility.CopyFile(source, destination);
        }

        private List<ApiLink> CreateApisFile()
        {
            Console.WriteLine("##[debug]Create Apis files");

            var apiLinks = new List<ApiLink>();

            var apisFolder = Path.Combine(_root, "build\\src\\apis");
            CreateFolders(apisFolder);

            var planckRepos = FileUtility.GetRepositoryRoot(_root);
            foreach (string dir in Directory.GetDirectories(planckRepos, "api-*", SearchOption.TopDirectoryOnly))
            {
                var apiRootFolder = new DirectoryInfo(dir).Name;
                var openapiFolder = Path.Combine(dir, "src", "openapi");

                var apiFiles = Directory.GetFiles(openapiFolder, "*.json");
                if (apiFiles.Length > 0)
                {
                    var destinationFolder = Path.Combine(apisFolder, apiRootFolder);
                    CreateFolders(destinationFolder);

                    foreach (string file in apiFiles)
                    {
                        var openapiFile = Path.GetFileName(file);
                        var destinationFile = Path.Combine(destinationFolder, openapiFile);
                        File.Copy(file, destinationFile, true);

                        var apiName = Path.GetFileNameWithoutExtension(file);
                        var docFile = Path.Combine(destinationFolder, apiName + ".md");
                        var pathToApi = $"./{apiName}.json";
                        var content = $"# API: {openapiFile}\n\n## OpenAPI Specification\n\n<swagger-ui src=\"{pathToApi}\"/>\n";
                        File.WriteAllText(docFile, content);

                        apiLinks.Add(new ApiLink(apiName, $"apis/{apiRootFolder}/{apiName}.md"));
                    }
                }
                else
                {
                    Console.WriteLine($"##[debug]no api file for {apiRootFolder}");
                }
            }
            return apiLinks;
        }

        private void CreateMkdocsProjectFile(IList<ApiLink> apiLinks)
        {
            Console.WriteLine("##[debug]Create Apis files");
            var source = Path.Combine(_root, "mkdocs.yml");
            var destination = Path.Combine(_root, "build", "mkdocs.yml");

            var projectFileBuilder = new MkdocsFileHelper(source, destination, _logger);
            projectFileBuilder.Generate(apiLinks);
        }        
    }
}
