using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{
    public class PluginBuildSearchRequest
    {
        public string? PlatformName { get; set; }
        public string? PlatformVersion { get; set; }
        public string FreeText { get; set; }
        public string Source { get; set; }
    }

    public class PluginBuildSearchResponse
    {
        public Build[] Builds { get; set; }
    }
}
