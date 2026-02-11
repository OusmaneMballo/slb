using System;

namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// Information about the last data point acquired
/// </summary>
/// <param name="ChannelName">Name of the OSDD Channel</param>
/// <param name="Time">The time  for the value</param>
/// <param name="Value">The value</param>
/// <param name="Unit">The unit of the value</param>
public record ModbusChannelData (
    string ChannelName, 
    DateTime Time, 
    double Value, 
    string Unit)
{ }