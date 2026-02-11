namespace Slb.Planck.Modbus.Logic.Configuration.Config;

public class LogOptions
{
    public const string Name = "Log";

    /// <summary>
    /// if true acquisition points are displayed in SEQ
    /// </summary>
    public bool ShowAcquisition { get; set; }

    /// <summary>
    /// if true 'DriverException' sent from the driver are logged in SEQ
    /// </summary>
    public bool LogDriverException { get; set; }

    /// <summary>
    /// if true 'DriverInformation' sent to the driver are logged in SEQ
    /// </summary>
    public bool LogDriverInformation { get; set; }
}