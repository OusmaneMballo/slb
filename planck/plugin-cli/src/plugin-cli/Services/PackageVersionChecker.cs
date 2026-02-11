using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Externals;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Services;

public class PackageVersionChecker : IPackageVersionChecker
{
    private static readonly string PROGRAM_NAME = "plugin-cli";

    private readonly ILoggerService _logger;

    public PackageVersionChecker(ILoggerService logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool IsTemplateInstalled(RDOption rd)
    {
        return TemplateUtility.IsTemplateInstalled(rd);
    }

    public string CheckForNewVersion()
    {
        return CheckVersions(
            FileUtility.GetCurrentVersion(),
            Choco.QueryVersion(PROGRAM_NAME));
    }

    public string CheckVersions(string local, string online)
    {
        if (string.IsNullOrEmpty(local) && string.IsNullOrEmpty(online))
        {
            return string.Empty;
        }
        var localVersion = local.Split(".");
        var onlineVersion = online.Split(".");

        for (int i = 0; i < onlineVersion.Length; i++)
        {
            if (int.Parse(onlineVersion[i]) > int.Parse(localVersion[i]))
            {
                return online;
            }
        }
        return local;
    }

    public void CheckPluginCli()
    {
        _logger.Log($"checking for a new version of the '{PROGRAM_NAME}'...");
        var currentVersion = FileUtility.GetCurrentVersion();
        var onlineVersion = Choco.QueryVersion(PROGRAM_NAME);
        var newVersion = CheckVersions(currentVersion, onlineVersion);

        if (newVersion == currentVersion)
        {
            _logger.LogSuccess($"You are up to date!");
        }

        if (newVersion == onlineVersion && currentVersion != onlineVersion)
        {
            _logger.LogWarning($"New version available: {newVersion}. Run command 'choco upgrade {PROGRAM_NAME}'");
        }
    }

    public void CheckPluginTemplateLocal(RDOption rd)
    {
        var templateName = TemplateUtility.GetTemplateName(rd);

        if (false == TemplateUtility.IsTemplateInstalled(rd))
        {
            _logger.LogWarning($"\n--- '{templateName}' is not installed! ---");
            _logger.LogWarning($"   >> Install it automatically ---");
            _logger.LogWarning($"   >> Executing command: ");
            TemplateUtility.InstallTemplate(rd);
        }
        else
        {
            var localVersion = TemplateUtility.GetLocalVersion(rd);
            _logger.LogWarning($"\n--- '{templateName}' template: version {localVersion} ---");
        }
    }

    public void CheckPluginTemplateOnLine(RDOption rd)
    {
        var templateName = TemplateUtility.GetTemplateName(rd);

        _logger.Log($"\nchecking for a new version of the '{templateName}'...");

        string localVersion = TemplateUtility.GetLocalVersion(rd);
        string onlineVersion = TemplateUtility.GetOnlineVersion(rd);
        string version = CheckVersions(localVersion, onlineVersion);

        if (string.IsNullOrEmpty(version))
        {
            _logger.LogWarning($"{templateName} is not installed! run command: 'dotnet new install {templateName}' to install it");
        }

        if (version == localVersion)
        {
            _logger.LogSuccess($"You are up to date!");
        }

        if (version == onlineVersion && localVersion != onlineVersion)
        {
            _logger.LogWarning($"New Plugin Template '{version}' is available! run command: 'dotnet new install {templateName}'");
        }
    }
}
