namespace Slb.Planck.Tools.PluginCli.Services
{
    public interface IPluginRenameService
    {
        void RenameAllFilesContent(string pluginPath, string oldName, string newName);
        void RenameDirectory(string pluginPath, string oldName, string newName);
        void RenameFiles(string pluginPath, string oldName, string newName);
    }
}
