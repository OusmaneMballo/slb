using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using NuGet.Versioning;
using Microsoft.Extensions.Options;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services
{
    public interface IReleaseService
    {
        Task<PlatformPluginRelease> GetPluginReleasesViewAsync(string pluginId, CancellationToken cancellationToken = default);
    }

    public class ReleaseService : IReleaseService
    {
        private readonly IPluginService _pluginService;
        private readonly IBuildService _buildService;
        private readonly IOptions<PlatformReleases> _platformReleases;
        private readonly ILogger<IReleaseService> _logger;

        public ReleaseService(
            IPluginService pluginService,
            IBuildService buildService,
            IOptions<PlatformReleases> platformReleases,
            ILogger<IReleaseService> logger)
        {
            _pluginService = pluginService;
            _buildService = buildService;
            _platformReleases = platformReleases;
            _logger = logger;
        }

        public async Task<PlatformPluginRelease> GetPluginReleasesViewAsync(string pluginId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(pluginId))
            {
                _logger.LogError("Invalid pluginId");
                throw new ProblemDetailsException("Invalid pluginId");
            }

            var plugin = await _pluginService.GetPluginAsync(pluginId, cancellationToken) ?? _pluginService.GetPluginByExternalId(pluginId);
            if (plugin == null)
            {
                _logger.LogError("Plugin not found");
                throw new ProblemDetailsException("Plugin not found");
            }

            var builds = await _buildService.GetBuildsAsync(plugin.PluginId, WellKnownBuildTypes.Production);

            var buildByPlatform = new Dictionary<string, (Build Build, SemanticVersion Version)>();
            foreach (var build in builds.Where(b => b.DeploymentTargets?.Length > 0))
            {
                if (!SemanticVersion.TryParse(build.Version, out var version))
                    continue;

                var platforms = build.DeploymentTargets
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Select(t => t.ToLowerInvariant().Replace(" ", string.Empty));
                foreach (var platform in platforms)
                {
                    if (!buildByPlatform.TryGetValue(platform, out var existing) || version > existing.Version)
                        buildByPlatform[platform] = (build, version);
                }
            }

            return new PlatformPluginRelease()
            {
                DrillOps = GroupByPlatform(WellKnownPlatforms.DrillOps, buildByPlatform),
                ConnectBHA = GroupByPlatform(WellKnownPlatforms.ConnectBHA, buildByPlatform),
            };
        }

        private SemanticVersion[] GetPlatformVersions(string platform)
        {
            if (_platformReleases.Value != null)
            {
                if (WellKnownPlatforms.DrillOps.Equals(platform, StringComparison.InvariantCultureIgnoreCase))
                    return _platformReleases.Value.DrillOps?.Select(SemanticVersion.Parse).ToArray();

                if (WellKnownPlatforms.ConnectBHA.Equals(platform, StringComparison.InvariantCultureIgnoreCase))
                    return _platformReleases.Value.ConnectBha?.Select(SemanticVersion.Parse).ToArray();
            }

            return Array.Empty<SemanticVersion>();
        }

        private PlatformPluginRelease.PluginRelease[] GroupByPlatform(string platform, Dictionary<string, (Build Build, SemanticVersion Version)> builds)
        {
            var result = new Dictionary<SemanticVersion, Build>();
            foreach (var key in builds.Keys.Where(k => k.StartsWith(platform)))
            {
                var target = SemanticVersion.Parse(key.Split(":").Last().Replace("*", "0"));
                result.TryAdd(target, builds[key].Build);
            }

            //add missing platform versions
            foreach (var platformVersion in GetPlatformVersions(platform))
                result.TryAdd(platformVersion, null);

            return result
                .OrderBy(p => p.Key)
                .Select(p => new PlatformPluginRelease.PluginRelease() { PlatformVersion = p.Key.ToString(), Plugin = p.Value }).ToArray();
        }

    }
}
