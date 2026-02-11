using Slb.Planck.Tools.PluginCli.Options;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Services;

public class ParametersChecker : IParametersChecker
{
    public void CheckParameters(PluginFactoryParameters parameters)
    {
        CheckName(parameters.Name);
        CheckPortNb(parameters.PortNb);
        CheckLocation(parameters.Location);
    }

    private static void CheckName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new PluginCliException("--name parameter is not specified");
        }

        if (!System.CodeDom.Compiler.CodeGenerator.IsValidLanguageIndependentIdentifier(name))
        {
            throw new PluginCliException($"--name parameter `{name}` is not a valid value.");
        }
    }

    private static void CheckPortNb(int portNb)
    {
        if ((portNb < 0) || (portNb > 65535))
        {
            throw new PluginCliException("--port parameter must be between 0 and 65535");
        }
    }

    private static void CheckLocation(string path)
    {
        if(Directory.Exists(path) && (Directory.GetDirectories(path).Length != 0 || Directory.GetFiles(path).Length != 0))
        {
            throw new PluginCliException($"--path `{path}` already exist and is not empty");
        }
    }
}
