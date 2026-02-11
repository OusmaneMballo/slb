using System.Net.Http.Headers;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Utils;
using Slb.Prism.Shared.Library.Discovery.Resolver;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory
{
    public interface IAccessTokenProvider
    {
        Task<string> GetAccessToken(string source, bool forceRefresh = false);
    }

    public sealed class AccessTokenProvider : IAccessTokenProvider, IDisposable
    {
        public class Options
        {
            public string Endpoint { get; set; } 
            public string SecretName { get; set; } 
        }
        
        private class JFrogTokenObject
        {
            public string access_token { get; set; }
            public long expires_in { get; set; }
            public string scope { get; set; }
            public string token_type { get; set; }
        }

        private readonly string ArtifactoryBaseUri = @"https://us2204aartd.jfrog.io/artifactory/";
        private readonly string ArifactoryTokenSecretName = "pluginstore-secret";

        private readonly IMemoryCache _tokenCache = new MemoryCache(new MemoryCacheOptions() { ExpirationScanFrequency = TimeSpan.FromMinutes(5) });
        private readonly ISecretResolver _secretResolver;

        public AccessTokenProvider(ISecretResolver secretResolver, IOptions<AccessTokenProvider.Options> options)
        {
            ArtifactoryBaseUri = options.Value?.Endpoint ?? ArtifactoryBaseUri;
            ArifactoryTokenSecretName= options.Value?.SecretName ?? ArifactoryTokenSecretName;

            _secretResolver = secretResolver;
        }

        public void Dispose() => _tokenCache.Dispose();

        public Task<string> GetAccessToken(string userName, bool forceRefresh = false)
        {
            return userName == null ? throw new ArgumentNullException(nameof(userName)) : GetAccessTokenInternal(userName, forceRefresh);
        }

        private Task<string> GetAccessTokenInternal(string userName, bool forceRefresh)
        {
            if (forceRefresh) _tokenCache.Remove(userName);

            return _tokenCache.GetOrCreateAsync<string>(userName,
                async cacheEntry =>
                {
                    var authResponse = await GetJFrogToken(userName);
                    cacheEntry.AbsoluteExpiration = DateTime.UtcNow.AddSeconds(authResponse.expires_in - 30);

                    return $"{userName}:{authResponse.access_token}";
                });
        }

        private string JFrogApiAccessToken => _secretResolver.GetSecretAsync(ArifactoryTokenSecretName).GetAwaiter().GetResult().MarshalToString();

        private async Task<JFrogTokenObject> GetJFrogToken(string username)
        {
            using (var client = new HttpClient() { BaseAddress = new Uri(ArtifactoryBaseUri) })
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "api/security/token");

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", JFrogApiAccessToken);
                request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"username", username},
                    {"expires_in", "3600"}, // in seconds
                    {"description", $"token for {username}" }
                });

                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var tokenObject = await response.Content.ReadAsAsync<JFrogTokenObject>();

                return tokenObject;
            }
        }
    }
}
