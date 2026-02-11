using Microsoft.IdentityModel.JsonWebTokens;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text.Json;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.Shared.Library.Discovery;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.UserManagement;

public interface IUserInfoProvider
{
    Task<UserInfo> GetUserInfo(JsonWebToken token);
}

internal class UserInfoProvider : IUserInfoProvider
{
    internal class Options
    {
        public string SauthUri { get; set; }
        public string DelfiCommunicator { get; set; }
        public string DelfiDepartment { get; set; }
    }

    private readonly MemoryCache _userInfoCache = new(new MemoryCacheOptions());
    private readonly Options _options;
    private readonly IServiceProvider _serviceProvider;

    public UserInfoProvider(IServiceProvider serviceProvider, IOptions<Options> options)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _options.DelfiDepartment = getDelfiDepartment();
    }

    public Task<UserInfo> GetUserInfo(JsonWebToken token)
    {
        return _userInfoCache.GetOrCreateAsync(token.Id, (entry) =>
        {
            entry.AbsoluteExpiration = token.ValidTo; // DateTimeOffset.FromUnixTimeSeconds(token.Payload.Exp ?? 0); //todo check
            return GetUserInfoInternal(token);
        });
    }

    private bool IsServiceAccount(JsonWebToken token, out UserInfo user)
    {
        user = null;

        var email = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value;
        if (email != null && MailAddress.TryCreate(email, out var mailAddress) && "delfiserviceaccount.com".Equals(mailAddress.Host, StringComparison.InvariantCultureIgnoreCase))
        {
            user = new UserInfo()
            {
                Email = mailAddress.Address,
                DisplayName = mailAddress.User,
            };
        }

        return user != null;
    }

    private async Task<UserInfo> GetUserInfoInternal(JsonWebToken token)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.UnsafeToString());

        if (!IsServiceAccount(token, out var userInfo))
        {
            userInfo = await GetCurrentUser(client);
        }
        userInfo.Roles = await GetUserRoles(userInfo, client);

        return userInfo;
    }

    private async Task<UserInfo> GetCurrentUser(HttpClient client)
    {
        var sauthSchema = await _serviceProvider.GetConfigurationValueAsync<string>(_options.SauthUri);
        var uri = new Uri(new Uri(sauthSchema), "userinfo");

        using var response = await client.GetAsync(uri);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserInfo>(content);
    }

    private async Task<string[]> GetUserRoles(UserInfo userInfo, HttpClient client)
    {
        List<string> roles = new List<string>();
        try
        {
            var delfiRoles = await GetDelfiCurrrentUserRoles(client);
            if (IsDelfiAdmin(delfiRoles))
            {
                roles.Add(WellKnownUserRoles.Admin);
            }
            else
            {
                roles.Add(WellKnownUserRoles.Reader);
            }
            roles.AddRange(GetFuseCurrrentUserRoles(userInfo));
        }
        catch (Exception)
        {
            // do we need this security?
            roles.Clear();
            roles.Add(WellKnownUserRoles.Reader);
        }
        return roles.Distinct().ToArray();
    }

    private async Task<string[]> GetDelfiCurrrentUserRoles(HttpClient client)
    {
        var delfiCommunicator = await _serviceProvider.GetConfigurationValueAsync<string>(_options.DelfiCommunicator);
        var uri = new Uri(new Uri(delfiCommunicator), "userassociation/accountAssociations");
        using var response = await client.PostAsync(uri, JsonContent.Create(new object()));

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var associations = JsonSerializer.Deserialize<List<AccountAssociation>>(content);

        var department = associations
            .SelectMany(a => a.DepartmentAssociations)
            .FirstOrDefault(d => _options.DelfiDepartment.Equals(d.Name, StringComparison.InvariantCultureIgnoreCase));
        if (department == null)
            return Array.Empty<string>();

        return associations
            .Where(a => a.GroupAssociations?.Length > 0)
            .SelectMany(a => a.GroupAssociations)
            .Where(g => !string.IsNullOrWhiteSpace(g?.Name) && (g.DepartmentId == department.DepartmentId))
            .Select(g => g.Name)
            .Distinct()
            .ToArray();
    }

    private string[] GetFuseCurrrentUserRoles(UserInfo userInfo)
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var userRoles = new List<string>();
            var userEntity = scope.ServiceProvider.GetRequiredService<IRepository<UserInfo>>();
            if (null != userEntity)
            {
                var userFound = userEntity.Query().FirstOrDefault(x => x.Email == userInfo.Email);
                if ((null != userFound) && (userFound.Roles.Length > 0))
                {
                    userRoles.AddRange(userFound.Roles);
                };
            }
            return userRoles
                    .Distinct()
                    .Where(x => !string.IsNullOrEmpty(x))
                    .ToArray();
        }
    }

    private static bool IsDelfiAdmin(IEnumerable<string> roles)
    {
        if (roles.Contains("fuse:admin") || roles.Contains("Admin"))
        {
            return true;
        }
        return false;
    }

    private string getDelfiDepartment()
    {
        var configResolver = _serviceProvider.GetRequiredService<IConfigResolver>();
        return configResolver.DelfiDepartmentKey.ToUnsecuredString();
    }
}
