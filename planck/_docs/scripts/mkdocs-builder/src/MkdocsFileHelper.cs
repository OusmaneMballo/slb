using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;

using YamlDotNet.Serialization;

using Slb.Planck.MkDocsBuilder.Objects;

namespace Slb.Planck.MkDocsBuilder
{
    internal class MkdocsFileHelper
    {
        private string _source;
        private string _destination;
        private Logger _logger;

        public MkdocsFileHelper(string source, string destination, Logger logger)
        {
            _source = source;
            _destination = destination;
            _logger = logger;
        }

        public void Generate(IList<ApiLink> apiLinks)
        {
            string content;
            try
            {
                var newProject = CreateNewProject(apiLinks);
                content = new Serializer().Serialize(newProject);
            }
            catch (Exception err)
            {
                _logger.AddError($"Fail to update mkdocs project file: {err.Message}");
                content = File.ReadAllText(_source);
            }

            File.WriteAllText(_destination, content);
        }

        private dynamic CreateNewProject(IList<ApiLink> apiLinks)
        {
            var content = File.ReadAllText(_source);
            var input = new StringReader(content);

            dynamic document = new Deserializer().Deserialize<ExpandoObject>(input);
            dynamic navNode = document.nav;

            var list = (List<object>)(navNode);
            var index = FindArticlesIndex(list);
            if (index != -1)
            {
                var newEntry = new Dictionary<string, List<Dictionary<string, string>>>
                {
                    { "Apis", BuildApiList(apiLinks) }
                };
                if (index >= list.Count)
                {
                    list.Add(newEntry);
                }
                else
                {
                    list.Insert(index + 1, newEntry);
                }
            }
            return document;
        }

        private List<Dictionary<string, string>> BuildApiList(IList<ApiLink> apiLinks)
        {
            var result = new List<Dictionary<string, string>>();
            foreach (var apiLink in apiLinks)
            {
                var value = new Dictionary<string, string>
                {
                    { apiLink.Name, apiLink.Link }
                };
                result.Add(value);
            }
            return result;
        }

        private int FindArticlesIndex(List<object> list)
        {
            int index = -1;
            for (int i = 0; i < list.Count; i++)
            {
                var item = (Dictionary<object, object>)list[i];
                // ATTENTION: Dictionary key is case sensitive and must match content in mkdocs.yml.
                if (item.ContainsKey("Articles"))
                {
                    index = i;
                    break;
                }
            }
            return index;
        }
    }
}
