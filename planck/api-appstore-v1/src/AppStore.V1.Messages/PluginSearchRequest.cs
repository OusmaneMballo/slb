namespace Slb.Planck.Apis.AppStore.V1.Messages
{
    /// <summary>
    /// Plugin search request
    /// </summary>
    public class PluginSearchRequest
    {
        /// <summary>
        /// Platform name: drillops or heisenberg
        /// </summary>
        public string? PlatformName { get; set; }

        /// <summary>
        /// Minimum supported version
        /// </summary>
        public string? PlatformVersion { get; set; }

        /// <summary>
        /// Search query
        /// </summary>
        public string FreeText { get; set; }
        
        /// <summary>
        /// Source type: prod or dev
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// Whether to return multiple versions per plugin
        /// </summary>
        public bool MultipleVersions { get; set; }
    }
}
