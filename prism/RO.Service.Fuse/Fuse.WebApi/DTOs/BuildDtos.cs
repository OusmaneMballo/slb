namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{

    public class BuildCreate : BuildEdit
    {
        public string PluginId { get; set; }
        public string BuildId { get; set; }
        public string Version { get; set; }
        public string BuildNumber { get; set; }
        public string SourceBranch { get; set; }
        public string SourceVersion { get; set; }
        public string SourceVersionMessage { get; set; }
        public string CommitUrl { get; set; }
        public string BuildUrl { get; set; }
        public string PackageUrl { get; set; }

        public string Manifest { get; set; }
        public string[] DeploymentTargets { get; set; }
    }


    public class BuildEdit
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string Icon { get; set; }
        public string[] Tags { get; set; }
    }




}
