namespace Modbus.Repository.Domains;

/// <summary>
/// A Modbus Device configuration 
/// </summary>
public class DeviceConfiguration
{
    /// <summary>
    /// Gets or sets the ID of the mapping configuration.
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
    /// Gets the creation date and time of the mapping configuration.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }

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
    /// Creation constructor
    /// </summary>
    public DeviceConfiguration(string id, string userName, string title, string deviceConfiguration)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        UserName = userName ?? throw new ArgumentNullException(nameof(userName));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Configuration = deviceConfiguration ?? throw new ArgumentNullException(nameof(deviceConfiguration));
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
