using System;

namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// Device configuration modele
/// </summary>
public class DeviceConfiguration
{
    /// <summary>
    /// Id device configuration
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// Gets or sets the username associated with the mapping configuration.
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// Gets or sets the title of the mapping configuration.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// the current state of the device
    /// </summary>
    public string Configuration { get; set; }

    /// <summary>
    /// Gets the creation date .
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Default constructor
    /// </summary>
    public DeviceConfiguration() 
    {
        Id = string.Empty;
        UserName = string.Empty;
        Title = string.Empty;
        Configuration = string.Empty;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Initialization constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userName"></param>
    /// <param name="title"></param>
    /// <param name="configuration"></param>
    /// <param name="createdAt"></param>
    public DeviceConfiguration(string id, string userName, string title, string configuration, DateTimeOffset createdAt)
    {
        Id = id;
        UserName = userName;
        Title = title;
        Configuration = configuration;
        CreatedAt = createdAt;
    }
}
