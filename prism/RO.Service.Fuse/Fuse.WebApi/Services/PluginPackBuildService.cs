using System.IO.Compression;
using Newtonsoft.Json;
using NuGet.Versioning;
using Slb.Planck.Apis.AppStore.Client;
using Slb.Planck.Apis.Plugins.Messages.Objects;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Plugin = Slb.Prism.RO.Service.Fuse.WebApi.Models.Plugin;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IPluginPackBuildService
{
    Task<Build> CreatePluginPack(Plugin pluginPack, Build buildDetails, CancellationToken cancellationToken = default);
}

public class PluginPackBuildService : IPluginPackBuildService
{
    private readonly IPluginService _pluginService;
    private readonly IBuildService _buildService;
    private readonly IAppStoreRpcClient _appStoreClient;
    private readonly ILogger _logger;

    private readonly string _downloadEndpoint;

    public PluginPackBuildService(IPluginService pluginService, IBuildService buildService, IAppStoreRpcClient appStoreRpcClient, IConfigResolver configResolver, ILogger logger)
    {
        _pluginService = pluginService;
        _appStoreClient = appStoreRpcClient;
        _buildService = buildService;
        _logger = logger;
        _downloadEndpoint = configResolver.PluginDownloadUrl;
    }

    public async Task<Build> CreatePluginPack(Plugin pluginPack, Build buildDetails, CancellationToken cancellationToken = default)
    {
        if (pluginPack == null)
            throw new ArgumentNullException(nameof(pluginPack));
        if (pluginPack.PluginType != WellKnownPluginTypes.PluginPack)
            throw new ArgumentException("Invalid plugin type", nameof(pluginPack));
        if (buildDetails == null)
            throw new ArgumentNullException(nameof(buildDetails));

        var errors = new Dictionary<string, string[]>();

        if (!SemanticVersion.TryParse(buildDetails.Version, out _))
            errors.Add(nameof(buildDetails.Version), new[] { "Invalid version format." });

        if (pluginPack.Plugins?.Length > 0)
        {
            var missingPlugin = pluginPack.Plugins
                .Where(pluginId => _pluginService.GetPluginByExternalId(pluginId) == null)
                .ToArray();
            if (missingPlugin.Length > 0)
                errors.Add(nameof(pluginPack.Plugins), new string[] { $"Missing plugins: {string.Join(',', missingPlugin)}" });
        }
        else
        {
            errors.Add(nameof(pluginPack.Plugins), new string[] { "Plugin list for plugin pack cannot be empty" });
        }

        if (errors.Count > 0)
            throw new ValidationProblemDetailsException("Invalid request", errors);

        var manifest = new PluginManifest()
        {
            Type = "pack",
            Publisher = "SLB",
            SchemaVersion = "2",
            Id = pluginPack.PluginId,
            Name = pluginPack.Name,
            DeploymentTargets = new List<string>(pluginPack.Platforms),
            Plugins = pluginPack.Plugins,
            Version = buildDetails.Version,
            Description = buildDetails.ShortDescription,
            Icon = buildDetails.Icon,
            Tags = buildDetails.Tags,
            Date = DateTimeOffset.UtcNow,
        };
        var manifestStr = JsonConvert.SerializeObject(manifest, Formatting.Indented);
        var plxFile = CreatePlxFileName(manifest.Id, manifest.Version);

        // fulfill build
        buildDetails.DeploymentTargets = pluginPack.Platforms;
        buildDetails.PluginId = pluginPack.PluginId;
        buildDetails.Manifest = manifestStr;
        buildDetails.PackageUrl = CreatePackageUrl(_downloadEndpoint, pluginPack.PluginId, plxFile);
        var build = await _buildService.CreateBuildAsync(buildDetails, cancellationToken);

        try
        {
            using var stream = await CreatePlxFile(manifestStr);
            await _appStoreClient.UploadAsync(new FileParameter(stream, plxFile), cancellationToken); // retry ?
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to upload {plxFile}");
            await _buildService.DeleteBuildAsync(build.Id, CancellationToken.None);

            throw;
        }

        return build;
    }

    private static async Task<Stream> CreatePlxFile(string manifest)
    {
        var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
        {
            var readmeEntry = archive.CreateEntry("manifest.json");
            await using (var writer = new StreamWriter(readmeEntry.Open()))
                await writer.WriteAsync(manifest);
        }
        memoryStream.Seek(0, SeekOrigin.Begin);
        return memoryStream;
    }

    public static string CreatePlxFileName(string id, string version)
    {
        return $"{id}-{version}.plx";
    }

    public static string CreatePackageUrl(string downloadEndpoint, string pluginId, string plxFile)
    {
        var baseUri = new Uri(downloadEndpoint);
        var uri = new Uri(baseUri, $"{pluginId}/{plxFile}");
        return uri.ToString();
    }
}
