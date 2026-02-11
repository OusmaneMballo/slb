using System.Text;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.Logic.Configuration;

public class ConfigurationChecker : IConfigurationChecker
{
    private readonly ILogger _logger;

    public ConfigurationChecker(ILogger logger)
    {
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public IList<string> Check(ModbusConfig config)
    {
        var errors = new List<string>();

        if (config == null)
        {
            errors.Add($"The configuration is null.");
            return errors;
        }

        if (config.Equipments == null || config.Equipments.Count == 0)
        {
            errors.Add($"The configuration has no equipments.");
            return errors;
        }

        foreach (var equipment in config.Equipments)
        {
            CheckEquipment(equipment, ref errors);
        }

        LogErrors(ref errors);
        return errors;
    }

    private static void CheckEquipment(ModbusEquipment equipment, ref List<string> errors)
    {
        if (equipment == null)
        {
            errors.Add("an equipment is empty.");
            return;
        }

        ConfigurationCheckerHelper.CheckEquipment(equipment, ref errors);

        if (equipment.Channels == null || equipment.Channels.Count == 0)
        {
            errors.Add($"The equipment '{equipment.Name}', has no channels.");
            return;
        }

        ConfigurationCheckerHelper.CheckChannels(equipment.Name, equipment.Channels, ref errors);

        ConfigurationCheckerHelper.CheckAdressesList(equipment.Name, equipment.Channels, ref errors);
    }

    private void LogErrors(ref List<string> errors)
    {
        if (errors.Count > 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Configuration errors:");
            foreach (var error in errors)
            {
                sb.AppendLine(error);
            }
            _logger.LogError(sb.ToString());
        }
    }
}
