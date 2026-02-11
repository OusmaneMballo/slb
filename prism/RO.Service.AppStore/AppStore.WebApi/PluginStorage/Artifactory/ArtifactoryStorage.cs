using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NuGet.Versioning;

using Slb.Planck.Apis.AppStore.V1.Messages;
using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Utils;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory;

public class ArtifactoryStorage : IPluginStorage
{
    public class Options
    {
        public string Endpoint { get; set; }
        public string UserName { get; set; }
    }

    private static readonly Lazy<JsonSerializerSettings> SerializerSettings
        = new(() => new JsonSerializerSettings { ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() } });

    private readonly Uri _baseUrl;
    private readonly string _userName;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly ILogger<IPluginStorage> _logger;

    public ArtifactoryStorage(
        IHttpClientFactory httpClientFactory,
        IAccessTokenProvider accessTokenProvider,
        IOptions<Options> options,
        ILogger<IPluginStorage> logger)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _accessTokenProvider = accessTokenProvider ?? throw new ArgumentNullException(nameof(accessTokenProvider));
        _baseUrl = !string.IsNullOrEmpty(options.Value?.Endpoint) ? new Uri(options.Value.Endpoint) : throw new ArgumentException("Endpoint was not specified", nameof(options));
        _userName = options.Value?.UserName ?? throw new ArgumentException("Artifactoty user was not specified", nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<PluginResponse> GetPlugin(string pluginId, string version, string source, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
            throw new ArgumentException($"Invalid {nameof(pluginId)}", nameof(pluginId));
        if (string.IsNullOrWhiteSpace(version))
            throw new ArgumentException($"Invalid {nameof(version)}", nameof(version));
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException($"Invalid {nameof(source)}", nameof(source));

        var response = await DoSearch(source, pluginId, cancellationToken);
        return new PluginResponse()
        {
            Plugin = ParseAndFilterByVersion(response, pluginId, version)
        };
    }

    public Task Download(string pluginId, string version, string source, Stream targetStream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
            throw new ArgumentException($"Invalid {nameof(pluginId)}", nameof(pluginId));
        if (string.IsNullOrWhiteSpace(version))
            throw new ArgumentException($"Invalid {nameof(version)}", nameof(version));
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException($"Invalid {nameof(source)}", nameof(source));

        return DownloadInternal(GetPlxUri(pluginId, version, source), targetStream, cancellationToken);
    }

    public async Task<(Stream, long)> Download(string pluginId, string version, string source, CancellationToken cancellationToken = default)
    {
        var response = await SendWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, GetPlxUri(pluginId, version, source)), cancellationToken);
        response.EnsureSuccessStatusCode();
        var length = response.Content.Headers.ContentLength ?? -1;
        return (await response.Content.ReadAsStreamAsync(cancellationToken), length);
    }

    public async Task PublishToStore(string pluginId, string version, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
            throw new ArgumentException($"Invalid {nameof(pluginId)}", nameof(pluginId));
        if (string.IsNullOrWhiteSpace(version))
            throw new ArgumentException($"Invalid {nameof(version)}", nameof(version));

        var copyRequest = ArtifactoryFactory.CreateCopyRequest(pluginId, version);
        var json = JsonConvert.SerializeObject(copyRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // check if plugin exists in dev repo before doing the copy
        var found = await GetPlugin(pluginId, version, "plugin-store-dev", cancellationToken);
        if (found.Plugin == null)
        {
            _logger.LogInformation("Publishing Plugin `{pluginId}/{version}`...", pluginId, version);
            await SendWithRetryAsync(() =>
                new HttpRequestMessage(HttpMethod.Post, ArtifactoryFactory.GetCopyUrl(_baseUrl, pluginId, version))
                {
                },
                cancellationToken);
        }
        else
        {
            _logger.LogInformation("Plugin `{pluginId}/{version}` is already in production.", pluginId, version);
        }
    }

    private Uri GetPlxUri(string pluginId, string version, string source) => new Uri(_baseUrl, $"{source}/{pluginId}/{pluginId}-{version}.plx");

    private async Task DownloadInternal(Uri plxUri, Stream targetStream, CancellationToken cancellationToken)
    {
        using var response = await SendWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, plxUri), cancellationToken);
        response.EnsureSuccessStatusCode();
        await response.Content.CopyToAsync(targetStream, cancellationToken);
    }

    public Task<Plugin[]> Search(PluginSearchRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));

        var repo = Sources.Dev.Equals(request.Source, StringComparison.InvariantCultureIgnoreCase) ? ArtifactoryRepo.Dev : ArtifactoryRepo.Prod;
        return SearchInternal(repo, request, cancellationToken);
    }

    private async Task<Plugin[]> SearchInternal(string[] repos, PluginSearchRequest request, CancellationToken cancellationToken)
    {
        var results = new ConcurrentBag<Plugin[]>();
        await Task.WhenAll(repos.Select(async (repo) =>
        {
            var plugins = await SearchInternal(repo, request, cancellationToken);
            results.Add(plugins);

        }));
        return results.SelectMany(p => p).ToArray();
    }

    private async Task<Plugin[]> SearchInternal(string repo, PluginSearchRequest request, CancellationToken cancellationToken)
    {
        var responseBody = await DoSearch(repo, request.FreeText, cancellationToken);
        return ParseResponse(responseBody, request.PlatformName, request.PlatformVersion, request.MultipleVersions);
    }

    private async Task<string> DoSearch(string repo, string query, CancellationToken cancellationToken)
    {
        using var httpResponse = await SendWithRetryAsync(() => CreateSearchRequestMessage(repo, query), cancellationToken);
        httpResponse.EnsureSuccessStatusCode();
        return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(Func<HttpRequestMessage> httpRequestFactory, CancellationToken cancellationToken)
    {
        using var httpClient = _httpClientFactory.CreateClient();

        var httpRequest = httpRequestFactory();
        httpRequest.Headers.Authorization = await CreateAuthorizationHeader(false);

        var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        //retry
        if (httpResponse.StatusCode == HttpStatusCode.Unauthorized || httpResponse.StatusCode == HttpStatusCode.Forbidden)
        {
            httpRequest.Dispose();
            httpRequest = httpRequestFactory();
            httpRequest.Headers.Authorization = await CreateAuthorizationHeader(true);

            httpResponse.Dispose();
            httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        return httpResponse;
    }

    private HttpRequestMessage CreateSearchRequestMessage(string repo, string queryText)
    {
        string body;
        var query = string.IsNullOrWhiteSpace(queryText) ? "*" : queryText;
        var lowerQuery = query.ToLower();
        if (lowerQuery == query)
        {
            body = @"items.find({
                        ""repo"": {""$eq"":""" + repo + @"""},
                        ""$and"": [
                            { ""@preRelease"": { ""$eq"": ""False""} },
                            { ""name"": { ""$match"":""*.plx""} },
                            { ""@*"": { ""$match"":""*" + query + @"*""} }
                        ]
                    })
                    .include(""name"", ""repo"", ""path"", ""created"", ""@*"")"; // Repo and path needs to be included for non-admin users -- https://www.jfrog.com/jira/browse/RTFACT-10159
        }
        else
        {
            //case-insensitive search not supported https://jfrog.atlassian.net/browse/RTFACT-14971
            body = @"items.find({
                        ""repo"": {""$eq"":""" + repo + @"""},
                        ""$and"": [
                            { ""@preRelease"": { ""$eq"": ""False""} },
                            { ""name"": { ""$match"":""*.plx""} },
                            { ""$or"":[
                                { ""@*"": { ""$match"":""*" + query + @"*""} },
                                { ""@*"": { ""$match"":""*" + lowerQuery + @"*""} }
                            ]}
                        ]
                    }).include(""name"", ""repo"", ""path"", ""created"", ""@*"")"; // Repo and path needs to be included for non-admin users -- https://www.jfrog.com/jira/browse/RTFACT-10159
        }

        return new HttpRequestMessage(HttpMethod.Post, new Uri(_baseUrl, "api/search/aql"))
        {
            Content = new StringContent(body, Encoding.UTF8, "text/plain"),
        };
    }

    private async Task<System.Net.Http.Headers.AuthenticationHeaderValue> CreateAuthorizationHeader(bool forceRefresh)
    {
        var credentials = await _accessTokenProvider.GetAccessToken(_userName, forceRefresh);
        return string.IsNullOrEmpty(credentials) ? null : new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Base64Utils.Encode(credentials));
    }

    private static Plugin[] ParseResponse(string response, string prodName, string prodVersion, bool multipleVersions)
    {
        var items = JsonConvert.DeserializeObject<ArtifactoryQueryResponse>(response, SerializerSettings.Value)?.Results;
        if (items == null || items.Count == 0)
            return Array.Empty<Plugin>();

        IEnumerable<PackageData> packages = items.Where(it => it.Properties.Any(p => "deploymentTargets".Equals(p.Key, StringComparison.InvariantCulture)));

        if (!(string.IsNullOrWhiteSpace(prodName) || string.IsNullOrWhiteSpace(prodVersion))
            //only need the major.minor.patch version from product version
            && SemanticVersion.TryParse(string.Join('.', prodVersion.Split('.').Take(3)), out var platformVersion)
            && !platformVersion.IsZeroVersion())
        {
            packages = packages.Where(pkg => FilterPlatform(pkg, prodName, platformVersion));
        }

        var plugins = packages.Select(ConvertToPlugin);
        return (multipleVersions ? plugins.OrderBy(p => p.Id).ThenBy(p => p.Version) : PluginUtils.FilterLatestVersions(plugins)).ToArray();
    }

    private static Plugin ParseAndFilterByVersion(string response, string pluginId, string version)
    {
        var items = JsonConvert.DeserializeObject<ArtifactoryQueryResponse>(response, SerializerSettings.Value)?.Results;
        if (items == null || items.Count == 0)
            return null;

        return items
               .Where(it => it.Properties.Any(p => "deploymentTargets".Equals(p.Key, StringComparison.InvariantCulture)))
               .Select(ConvertToPlugin)
               .FirstOrDefault(p => pluginId.Equals(p.Id, StringComparison.InvariantCultureIgnoreCase) && p.Version == version);
    }

    private static bool FilterPlatform(PackageData data, string prodName, SemanticVersion platformVersion)
    {
        (string ProdName, string Version) GetPluginTargetPlatformVersions(Prop[] props, string prod)
            => props.Select(prop =>
                {
                    var values = prop.Value.Split(":");
                    return (values[0].Trim(), values[1].Replace(" ", "").Split(',').First());
                })
                .FirstOrDefault(p => p.Item1 == prod);

        var targetVersions = data.Properties.Where(p => "deploymentTargets".Equals(p.Key, StringComparison.InvariantCulture)).ToArray();
        if (targetVersions.Length > 0 && SemanticVersion.TryParse(GetPluginTargetPlatformVersions(targetVersions, prodName).Version, out var version))
        {
            return version <= platformVersion;
        }

        return false;
    }

    private static Plugin ConvertToPlugin(PackageData pkgData)
    {
        string GetProperty(string key, string fallBackValue = "")
            => pkgData.Properties.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.InvariantCultureIgnoreCase))?.Value ?? fallBackValue;

        IEnumerable<string[]> GetArrayObject(string key)
        {
            var props = pkgData.Properties
                .Where(p => string.Equals(p.Key, key, StringComparison.InvariantCultureIgnoreCase))
                .ToArray();
            if (props.Length == 0)
                return null;

            return props
                .Where(p => !string.IsNullOrEmpty(p.Value))
                .Select(p => p.Value.Split("|"))
                .Where(array => array.Length > 1)
                .ToArray();
        }

        PluginDependency[] GetDependencies(string key) =>
            GetArrayObject(key)?
                .Select(array => new PluginDependency() { Name = array[0], Version = array[1], Description = array.Length > 2 ? array[2] : null })
                .ToArray();

        var features = GetArrayObject("features")?
            .Select(array => new PluginFeature() { Id = array[0], Name = array[1], Description = array.Length > 2 ? array[2] : null })
            .ToArray();

        return new Plugin
        {
            Source = pkgData.Repo,
            Version = GetProperty("version"),
            Id = GetProperty("id"),
            Name = GetProperty("name", pkgData.Name),
            Description = GetProperty("description"),
            Icon = GetProperty("icon"),
            Publisher = GetProperty("publisher"),
            Date = DateTime.Parse(pkgData.Created).ToUniversalTime(),
            Tags = pkgData.Properties.Where(p => p.Key == "tags").Select(p => p.Value).ToArray(),
            Features = features,
            ServiceDependencies = GetDependencies(nameof(Plugin.ServiceDependencies)),
            PluginDependencies = GetDependencies(nameof(Plugin.PluginDependencies)),
            DockerDependencies = GetDependencies(nameof(Plugin.DockerDependencies)),
        };
    }

    public async Task HideFromProduction(string pluginId, string version, bool isHidden, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
            throw new ArgumentException($"Invalid {nameof(pluginId)}", nameof(pluginId));
        if (string.IsNullOrWhiteSpace(version))
            throw new ArgumentException($"Invalid {nameof(version)}", nameof(version));

        var source = (isHidden) ? ArtifactoryRepo.Prod : ArtifactoryRepo.Dev;
        // check if plugin exists in prod repo before doing the copy
        var found = await GetPlugin(pluginId, version, source, cancellationToken);
        if (found.Plugin != null)
        {
            _logger.LogInformation($"moving Plugin `{pluginId}/{version}`...", pluginId, version);
            await SendWithRetryAsync(() =>
                new HttpRequestMessage(HttpMethod.Post, ArtifactoryFactory.GetMoveUrl(_baseUrl, pluginId, version, isHidden))
                {
                },
                cancellationToken);
        }
        else
        {
            _logger.LogInformation($"Plugin `{pluginId}/{version}` is not in production.", pluginId, version);
        }
    }
}
