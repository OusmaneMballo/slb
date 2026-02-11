using MongoDB.Bson;
using MongoDB.Driver;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using System.Text.RegularExpressions;
using NuGet.Versioning;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services
{
    public interface ISearchService
    {
        Task<Build[]> Search(string queryText, string platform, string version, CancellationToken cancellationToken = default);
    }
    
    public class SearchService: ISearchService
    {
        private readonly IMongoRepository<Build> _repository;

        public SearchService(IMongoRepository<Build> repository)
        {
            _repository = repository;
        }

        public async Task<Build[]> Search(string queryText, string platform, string version, CancellationToken cancellationToken = default)
        {
            if (queryText == null) throw new ArgumentNullException(nameof(queryText));

            platform = platform?.ToLowerInvariant().Trim();

            SemanticVersion targetPlatformVersion = null;
            if (!string.IsNullOrEmpty(platform) && !string.IsNullOrWhiteSpace(version))
                targetPlatformVersion = SemanticVersion.Parse(version);

            var filterBuilder = Builders<Build>.Filter;

            var filter = filterBuilder.Eq(b => b.IsHidden, false);

            var regexText = Regex.Escape(queryText);
            var freeTextFilter = filterBuilder.Regex(b => b.Name, new BsonRegularExpression(regexText, "i"));
            freeTextFilter = filterBuilder.Or(freeTextFilter, filterBuilder.Regex(b => b.PluginId, new BsonRegularExpression(regexText, "i")));
            freeTextFilter = filterBuilder.Or(freeTextFilter, filterBuilder.AnyEq(r => r.Tags, queryText.ToLower()));

            filter = filterBuilder.And(filter, freeTextFilter);

            var latest = new Dictionary<string, (Build Build, SemanticVersion Version)>();

            using var cursor = await _repository.Find(filter, cancellationToken);
            foreach (var build in cursor.ToEnumerable(cancellationToken))
            {
                if (!PlatformMatch(build, platform, targetPlatformVersion))
                    continue;

                // get only the latest
                if (SemanticVersion.TryParse(build.Version, out var buildVersion))
                {
                    if (!latest.TryGetValue(build.PluginId, out var existing) || buildVersion > existing.Version)
                        latest[build.PluginId] = (build, buildVersion);
                }
            }

            return latest.Values.Select(v => v.Build).ToArray();
        }

        private static bool PlatformMatch(Build build, string platform, SemanticVersion platformVersion)
        {
            if (string.IsNullOrEmpty(platform))
                return true;

            (string ProdName, string Version) GetPluginTargetPlatformVersions(string[] deploymentTargets, string prod)
                => deploymentTargets.Select(prop =>
                {
                    var values = prop.Split(":");
                    return (values[0].Trim(), values[1].Replace(" ", "").Split(',').First());
                })
                    .FirstOrDefault(p => p.Item1 == prod);

            if (build.DeploymentTargets?.Length > 0 && SemanticVersion.TryParse(GetPluginTargetPlatformVersions(build.DeploymentTargets, platform).Version, out var version))
            {
                return platformVersion == null || version <= platformVersion;
            }

            return false;
        }
    }
}
