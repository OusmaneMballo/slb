using Microsoft.Extensions.Logging;
using Slb.Planck.Tools.PluginCli.Services;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Options
{
    public class PluginRename
    {
        private string PluginPath { get; }
        private string OldName { get; }
        private string NewName { get; }
        private readonly ILoggerService _logger;
        private readonly IPluginRenameService _pluginRenameService;

        public PluginRename(string pluginPath, string oldName, string newName, ILoggerService logger, IPluginRenameService pluginRenameService)
        {
            PluginPath = pluginPath ?? throw new ArgumentNullException(nameof(pluginPath));
            OldName = oldName ?? throw new ArgumentNullException(nameof(oldName));
            NewName = newName ?? throw new ArgumentNullException(nameof(newName));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _pluginRenameService = pluginRenameService ?? throw new ArgumentNullException(nameof(pluginRenameService));
        }

        public void RenamePlugin()
        {
            try
            {
                var choice = string.Empty;
                if (CheckDataBaseExist())
                {
                    choice = DisplayOptions();
                }

                if ((choice.ToLower().Equals("y") || choice.ToLower().Equals("yes")) || string.IsNullOrEmpty(choice))
                {
                    _logger.LogSuccess($"Renaming {OldName} plugin...");
                    _pluginRenameService.RenameAllFilesContent(PluginPath, OldName, NewName);
                    _pluginRenameService.RenameFiles(PluginPath, OldName, NewName);
                    _pluginRenameService.RenameDirectory(PluginPath, OldName, NewName);
                }
                else
                {
                    _logger.LogSuccess($"Renaming {OldName} plugin canceled...");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        private bool CheckDataBaseExist()
        {
            if (Directory.Exists(PluginPath))
            {
                var databasePath = Path.Combine(PluginPath, $"{OldName}.Data", "Migrations");
                if (Directory.Exists(databasePath) && Directory.GetFiles(databasePath, "**.**") != null)
                {
                    return true;
                }
                Directory.Exists(Path.Combine(PluginPath, $"{OldName}.Data", "Migrations"));
            }
            return false;
        }

        private string DisplayOptions()
        {
            _logger.LogWarning("---- An Existed database was detected ----");
            _logger.LogWarning("If you are using a sqlite database, you may lose your data. We recommend that you save your data before continuing");
            _logger.Log("Yes[Y]: Continue\nNo[N]: Cancel");

            var response = string.Empty;

            do
            {
                response = Console.ReadLine();
            } while (!(response!.ToLower().Equals("y") || response.ToLower().Equals("yes")) && !(response.ToLower().Equals("n") || response.ToLower().Equals("no")));

            return response;
        }
    }
}
