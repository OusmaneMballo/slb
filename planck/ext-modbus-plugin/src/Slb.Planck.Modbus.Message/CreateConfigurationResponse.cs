namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Answer to a CreateConfigurationRequest
/// </summary>
public class CreateConfigurationResponse
{
    /// <summary>
    /// Configuration created Id
    /// </summary>
    public string ConfigurationId { get; set; }
}
