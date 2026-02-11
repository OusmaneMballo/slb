using System.Security;

using Slb.Prism.Shared.Library.Discovery.Resolver;

namespace Slb.Prism.RO.Service.Fuse.WebApi;

public interface IConfigResolver
{
    SecureString StorageAccountConnectionString { get; }
    SecureString SendGridApiKey { get; }
    SecureString DelfiDepartmentKey { get; }

    string AppStoreUrl { get; }

    //need to replace with app store
    string PluginDownloadUrl { get; }

    string[] FuseAdministrators { get; }

    string FuseEmail{ get; }
}

public class ConfigResolver : IConfigResolver
{
    private readonly ISecretResolver _secretResolver;
    private readonly IConfigurationResolver _configurationResolver;
    private readonly IConfiguration _configuration;

    public ConfigResolver(ISecretResolver secretResolver, IConfigurationResolver configurationResolver, IConfiguration configuration)
    {
        _secretResolver = secretResolver;
        _configurationResolver = configurationResolver;
        _configuration = configuration;

    }

    public SecureString StorageAccountConnectionString => GetSensitiveValueAsync("StorageAccount-Fuse-ConnectionString").Result;

    /// <summary>
    /// get the address of the AppStore Service
    /// </summary>
    /// <returns></returns>
    public string AppStoreUrl
    {
        get
        {
            var uriKey = _configuration.GetSection("AppStore").GetSection("UriKey").Value;
            var baseUrl = _configurationResolver.GetAsync(uriKey).Result;
            return baseUrl;
        }
    }

    public string PluginDownloadUrl { get; } = "https://us2204aartd.jfrog.io/artifactory/extensions/";

    public SecureString SendGridApiKey
    {
        get
        {
            var keyName = _configuration.GetSection("ServiceNotification").GetSection("ApiKey").Value;
            return GetSensitiveValueAsync(keyName).Result;
        }
    }
    public SecureString DelfiDepartmentKey
    {
        get
        {
            var keyName = _configuration.GetSection("DelfiCommunicator").GetSection("DelfiDepartmentKey").Value;
            return GetSensitiveValueAsync(keyName).Result;
        }
    }

    public string[] FuseAdministrators
    {
        get
        {
            return _configuration.GetSection("FuseAdministrators").Get<string[]>();
        }
    }

    public string FuseEmail
    {
        get
        {
            return _configuration.GetSection("ServiceNotification").GetSection("EmailSender").Value;
        }
    }


    private string GetFromConsul(string key)
    {
        return _configurationResolver.GetAsync(key)?.Result;
    }

    private async Task<SecureString> GetSensitiveValueAsync(string key)
    {
        var secretName = string.IsNullOrEmpty(_configurationResolver.Environment)
            ? key
            : _configurationResolver.Environment + "-" + key;
        return await _secretResolver.GetSecretAsync(secretName).ConfigureAwait(false);
    }
}