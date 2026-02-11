namespace Slb.Planck.MkDocsBuilder.Objects
{
    internal class ApiLink
    {
        public ApiLink(string name, string link)
        {
            Name = name;
            Link = link;
        }

        public string Name { get; set; }
        public string Link { get; set; }
    }
}
