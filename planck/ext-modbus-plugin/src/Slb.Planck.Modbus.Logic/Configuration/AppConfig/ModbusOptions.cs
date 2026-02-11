namespace Slb.Planck.Modbus.Logic.Configuration.Config;

public class ModbusOptions
{
    public const string Name = "Modbus";

    /// <summary>
    /// Modbus device timeout in ms
    /// </summary>
    public uint RespondTimeout { get; set; } = 3000;

    /// <summary>
    /// number of retries
    /// </summary>
    public uint Retries { get; set; } = 3;

    /// <summary>
    /// wait time before retry in milliseconds
    /// </summary>
    public uint WaitToRetry { get; set; } = 1000;

    /// <summary>
    /// Polling frequency in milliseconds
    /// </summary>
    public uint PollFrequency { get; set; } = 1000;

    /// <summary>
    /// Phase in milliseconds
    /// </summary>
    public uint Phase { get; set; } = 200;

    /// <summary>
    /// If non-zero, this will cause a second reply to be read if the first is behind 
    /// the sequence number of the request by less than this number. 
    /// For example, set this to 3, and if when sending request 5, response 3 is read, 
    /// we will attempt to re-read responses.
    /// </summary>
    public uint RetryOnOldResponseThreshold { get; set; } = 0;
}