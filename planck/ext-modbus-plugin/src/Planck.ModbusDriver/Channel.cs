//-----------------------------------------------------------------------
// <copyright file="Channel.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Diagnostics;

using Slb.Planck.Modbus.IModbusPackage;

namespace Slb.Planck.Modbus.ModbusDriver;

/// <summary>
/// Channel Modbus Data Type Representation
/// </summary>
public enum ModbusDataType
{
    Undefined,
    Coil,
    Int16,
    Int16SB,
    UInt16,
    UInt16SB,
    Int32,
    Int32SW,
    Int32SB,
    UInt32,
    UInt32SW,
    UInt32SB,
    Int64,
    UInt64,
    Float,
    FloatSW,
    FloatSB,
    Double
}

/// <summary>
/// Channel Modbus Data Type Representation
/// </summary>
public enum ChannelDataType
{
    Undefined,
    Tag,
    Status
}

/// <summary>
/// Channel class
/// </summary>
public class Channel
{
    private readonly ModbusServerMessage _modbusServer;
    private readonly string _driverClientName;
    private readonly Scaling _scalingValue;
    private readonly Range _rangeValue;

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    /// <param name="id">channel id</param>
    /// <param name="driverclientname">driver client name</param>
    public Channel(string id, string driverclientname)
    {
        if (string.IsNullOrEmpty(driverclientname)) throw new ArgumentNullException(nameof(driverclientname));

        Uuid = id;
        _driverClientName = driverclientname;
        _modbusServer = new ModbusServerMessage("Channel  Set");
        _scalingValue = new Scaling(_driverClientName);
        _rangeValue = new Range(_driverClientName);
    }

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// Gets or sets the source unit
    /// </summary>
    public string AcquisitionUnit { get; set; }

    /// <summary>
    /// Gets or sets the measurement type
    /// </summary>
    public string MeasurementType { get; set; }

    /// <summary>
    /// Gets or sets Status
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// Gets or sets the start address
    /// </summary>
    public string StartAddressStr { get; set; }

    /// <summary>
    /// Gets or sets the start address
    /// </summary>
    public ushort StartAddress { get; set; }

    /// <summary>
    /// Gets or sets the ModbusDataType
    /// </summary>
    public string ModbusDataTypeStr { get; set; }

    /// <summary>
    /// Gets or sets the ModbusDataType
    /// </summary>
    public ModbusDataType Modbusdatatype { get; set; }

    /// <summary>
    /// Gets or sets the ModbusDataType
    /// </summary>
    public ChannelDataType Channeldatatype { get; set; }

    /// <summary>
    /// Gets or sets the Bit Position
    /// </summary>
    public ushort BitPosition { get; set; }

    /// <summary>
    /// Gets or sets the equipment parent
    /// </summary>
    public string EquipmentParent { get; set; }

    /// <summary>
    /// Gets or sets the Scaling
    /// </summary>
    public string ScalingAvailable { get; set; }

    /// <summary>
    /// Gets or sets the Uuid
    /// </summary>
    public string Uuid { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public bool ChannelValidated { get; set; }

    /// <summary>
    /// Finalize Channel by converting string values to proper numerical values
    /// </summary>
    public void FinalizeAndValidate()
    {
        ChannelValidated = true;

        if (string.IsNullOrEmpty(AcquisitionUnit))
        {
            AcquisitionUnit = "Unitless";
        }

        if (string.IsNullOrEmpty(MeasurementType))
        {
            MeasurementType = "Dimensionless";
        }

        // both should be validated or not
        if ((_scalingValue.ScalingValidated && !_rangeValue.RangeValidated) || (!_scalingValue.ScalingValidated && _rangeValue.RangeValidated))
        {
            _scalingValue.ScalingValidated = false;
            _rangeValue.RangeValidated = false;
            SendDriverErrorMessage("Channel::FinalizeAndValidate - Wrong scaling or range.");
            ChannelValidated = false;
        }

        // Check for null channel name
        if (string.IsNullOrEmpty(ChannelName))
        {
            SendDriverErrorMessage("Channel::FinalizeAndValidate - Null Channel name - channel not validated");
            ChannelValidated = false;
        }

        if (string.IsNullOrEmpty(StartAddressStr))
        {
            SendDriverErrorMessage("Channel::FinalizeAndValidate - Null or empty Modbus address = channel not validated");
            ChannelValidated = false;
        }
        else
        {
            StartAddressStr = StartAddressStr.Trim();
            // Convert start address string
            try
            {
                StartAddress = Convert.ToUInt16(StartAddressStr);
            }
            catch (FormatException)
            {
                string message = string.Format("Exception::Channel::FinalizeAndValidate - The {0} value {1} is not in a recognizable format.", StartAddressStr.GetType().Name, StartAddressStr);

                SendDriverErrorMessage(message);

                ChannelValidated = false;
            }
            catch (OverflowException)
            {
                SendDriverErrorMessage($"Exception::Channel::FinalizeAndValidate - {StartAddressStr} is outside the range of the UInt16 type.");
                ChannelValidated = false;
            }
        }
    }

    /// <summary>
    /// Scaling for channel
    /// </summary>
    /// <returns>Scaling</returns>
    public Scaling GetScaling()
    {
        return _scalingValue;
    }

    /// <summary>
    /// Range for channel
    /// </summary>
    /// <returns>Range</returns>
    public Range GetRange()
    {
        return _rangeValue;
    }

    /// <summary>
    /// Scale value.
    /// </summary>
    /// <param name="value">value to scale</param>
    /// <returns>float</returns>
    public float GetScaledValue(float value)
    {
        float scaledvalue = float.NaN;
        if (_rangeValue.RangeValidated && ((_rangeValue.UpperRange - _rangeValue.LowerRange) != 0F))
        {
            // do first transformation to get current from raw
            float slope = (_scalingValue.CurrentMax - _scalingValue.CurrentMin) / (_rangeValue.UpperRange - _rangeValue.LowerRange);
            float intercept = _scalingValue.CurrentMax - (slope * _rangeValue.UpperRange);
            float current = (value * slope) + intercept;

            // do second transformation to get process value from current
            if (_scalingValue.ProcessMax == 0 && _scalingValue.ProcessMin == 0)
            {
                scaledvalue = current;
            }
            else if ((_scalingValue.CurrentMax - _scalingValue.CurrentMin) != 0F)
            {
                slope = (_scalingValue.ProcessMax - _scalingValue.ProcessMin) / (_scalingValue.CurrentMax - _scalingValue.CurrentMin);
                intercept = _scalingValue.ProcessMax - (slope * _scalingValue.CurrentMax);
                scaledvalue = (current * slope) + intercept;
            }
        }

        return scaledvalue;
    }

    /// <summary>
    /// Where driver exception message is generated it is also logged to Nlog
    /// </summary>
    /// <param name="reason">reason for driver exception</param>
    private void SendDriverErrorMessage(string reason)
    {
        string propertyName = ReturnPropertyName("DriverException");

        MessageDriverException messageException = new MessageDriverException()
        {
            PropertyName = propertyName,
            Reason = reason,
            UtcNow = DateTime.UtcNow
        };
        _modbusServer.PublishEvent<ChannelDriverException, MessageDriverException>(new ChannelDriverException(), messageException);
        Debug.WriteLine($"[DRV] {propertyName} - {reason}");
    }

    /// <summary>
    /// Return property taged with driver name
    /// </summary>
    /// <param name="propertyIn">reason for driver exception</param>
    /// <returns>string</returns>
    private string ReturnPropertyName(string propertyIn)
    {
        return $"{_driverClientName}.{propertyIn}";
    }
}
