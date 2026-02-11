namespace Slb.Prism.RO.Service.Fuse.WebApi.Models
{
    public class PlatformPluginRelease
    {
        public class PluginRelease
        {
            public string PlatformVersion { get; set; }
            public Build Plugin { get; set; }
        }
        
        public PluginRelease[] DrillOps { get; set; }
        public PluginRelease[] ConnectBHA { get; set; }
    }
}
