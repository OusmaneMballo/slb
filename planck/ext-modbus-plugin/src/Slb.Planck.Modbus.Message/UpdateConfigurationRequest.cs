namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to update a user configuration
/// </summary>
public class UpdateConfigurationRequest
{
    /// <summary>
    /// a name that identify the configuration.
    /// </summary>
    public string Id { get; set; }
}
