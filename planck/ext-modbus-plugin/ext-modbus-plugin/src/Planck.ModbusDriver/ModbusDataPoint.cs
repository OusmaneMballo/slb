//-----------------------------------------------------------------------
// <copyright file="ModbusDataPoint.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusDataPoint
{
    /// <summary>
    /// constructor
    /// </summary>
    /// <param name="channel">channel id</param>
    public ModbusDataPoint(Channel channel)
    {
        this.Uuid = channel.Uuid;
        this.ChannelName = channel.ChannelName;
        this.ModbusDataTypeStr = channel.ModbusDataTypeStr;
        this.AcquisitionUnit = channel.AcquisitionUnit;
        this.MeasurementType = channel.MeasurementType;
    }

    /// <summary>
    /// constructor
    /// </summary>
    public ModbusDataPoint()
    {
        this.Uuid = string.Empty;
        this.ChannelName = string.Empty;
        this.ModbusDataTypeStr = string.Empty;
        this.AcquisitionUnit = string.Empty;
        this.MeasurementType = string.Empty;
    }

    /// <summary>
    /// Gets or sets the Uuid
    /// </summary>
    public string Uuid { get; set; }

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// Gets or sets the ModbusDataType
    /// </summary>
    public string ModbusDataTypeStr { get; set; }

    /// <summary>
    /// Gets or sets the source unit
    /// </summary>
    public string AcquisitionUnit { get; set; }

    /// <summary>
    /// Gets or sets the measurement type
    /// </summary>
    public string MeasurementType { get; set; }

    /// <summary>
    /// Gets or sets the MilliSinceEpoch
    /// </summary>
    public long MilliSinceEpoch { get; set; }

    /// <summary>
    /// Gets or sets the value
    /// </summary>
    public object ReadDataValue { get; set; }

    /// <summary>
    /// Gets or sets the value
    /// </summary>
    public object WriteDataValue { get; set; }

    /// <summary>
    /// Gets or sets the value
    /// </summary>
    public object[] WriteArrayDataValue { get; set; }

    /// <summary>
    /// Copy data point
    /// </summary>
    /// <param name="dataPoint">data point to copy</param>
    public void InternalCopy(ModbusDataPoint dataPoint)
    {
        this.Uuid = dataPoint.Uuid;
        this.ChannelName = dataPoint.ChannelName;
        this.ModbusDataTypeStr = dataPoint.ModbusDataTypeStr;
        this.AcquisitionUnit = dataPoint.AcquisitionUnit;
        this.MeasurementType = dataPoint.MeasurementType;
        this.MilliSinceEpoch = dataPoint.MilliSinceEpoch;
        this.ReadDataValue = dataPoint.ReadDataValue;
        this.WriteDataValue = dataPoint.WriteDataValue;
    }
}
