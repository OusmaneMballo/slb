using System.ComponentModel.DataAnnotations;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to create a user configuration
/// </summary>
public class CreateConfigurationRequest
{
    /// <summary>
    /// The configuration title
    /// </summary>
    [Required]
    public string Title { get; set; }

    /// <summary>
    /// The device configuration
    /// </summary>
    [Required]
    public string Configuration { get; set; }
}
