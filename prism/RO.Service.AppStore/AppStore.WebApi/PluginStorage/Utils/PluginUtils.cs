using NuGet.Versioning;
using Slb.Planck.Apis.AppStore.V1.Messages;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Utils
{
    internal static class PluginUtils
    {
        public static IEnumerable<Plugin> FilterLatestVersions(IEnumerable<Plugin> plugins)
        {
            if (plugins == null)
                return Enumerable.Empty<Plugin>();

            var latest = new Dictionary<string, (Plugin Pugin, SemanticVersion Version)>();
            foreach (var plugin in plugins)
            {
                if (plugin.Id != null && SemanticVersion.TryParse(plugin.Version, out var version))
                {
                    if (!latest.TryGetValue(plugin.Id, out var existing) || version > existing.Version)
                        latest[plugin.Id] = (plugin, version);
                }
            }
            return latest.Values.Select(p => p.Pugin);
        }
    }


    internal static class SemanticVersionExtensions
    {
        public static bool IsZeroVersion(this SemanticVersion version) => version.Major == 0 && version.Minor == 0 && version.Patch == 0;
    }

}
