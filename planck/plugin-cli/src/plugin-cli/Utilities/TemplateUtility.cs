using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Externals;

namespace Slb.Planck.Tools.PluginCli.Utilities;

public static class TemplateUtility
{
    public const string PLUGIN_TEMPLATE_SHORT_NAME = "planck-plugin";
    public const string PLUGIN_TEMPLATE_NAME = "Slb.Planck.Template.Plugin";

    public static bool IsTemplateInstalled(RDOption rd)
    {
        var templateName = GetTemplateShortName(rd);
        string result = DotNet.CheckTemplateInstalled(templateName);
        return !result.Contains("[Error]");
    }

    public static void InstallTemplate(RDOption rd)
    {
        var templateName = GetTemplateName(rd);
        DotNet.InstallPluginTemplate(templateName);
    }

    public static string GetLocalVersion(RDOption rd)
    {
        var templateName = GetTemplateName(rd);
        return DotNet.GetTemplateLocalVersion(templateName);
    }

    public static string GetOnlineVersion(RDOption rd)
    {
        var templateName = GetTemplateName(rd);
        return Nuget.Search(templateName);
    }

    public static string GetTemplateName(RDOption rd)
    {
        switch(rd)
        {
            case RDOption.rd_24_04:
                return $"{PLUGIN_TEMPLATE_NAME}.rd-24-04";
            case RDOption.rd_23_10:
                return $"{PLUGIN_TEMPLATE_NAME}.rd-23-10";
            default:
                return $"{PLUGIN_TEMPLATE_NAME}.master";
        }
    }

    public static string GetTemplateShortName(RDOption rd)
    {
        switch (rd)
        {
            case RDOption.rd_24_04:
                return $"{PLUGIN_TEMPLATE_SHORT_NAME}-rd-24-04";
            case RDOption.rd_23_10:
                return $"{PLUGIN_TEMPLATE_SHORT_NAME}-rd-23-10";
            default:
                return $"{PLUGIN_TEMPLATE_SHORT_NAME}-master";
        }
    }
}
