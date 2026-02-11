//-----------------------------------------------------------------------
// <copyright file="Range.cs" company="Schlumberger">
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

public class Range
{
    private readonly ModbusServerMessage _modbusServer;
    private readonly string _driverClientName;

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    /// <param name="driverclientname">driver client name</param>
    public Range(string driverclientname)
    {
        if (string.IsNullOrEmpty(driverclientname)) throw new ArgumentNullException(nameof(driverclientname));

        _driverClientName = driverclientname;
        _modbusServer = new ModbusServerMessage("Range  Set");

        RangeValidated = false;
        LowerRangeStr = string.Empty;
        LowerRange = 0.0F;
        UpperRangeStr = string.Empty;
        UpperRange = 0.0F;
    }

    /// <summary>
    /// Gets or sets the lower bound
    /// </summary>
    public string LowerRangeStr { get; set; }

    /// <summary>
    /// Gets or sets the lower bound
    /// </summary>
    public float LowerRange { get; set; }

    /// <summary>
    /// Gets or sets the upper bound
    /// </summary>
    public string UpperRangeStr { get; set; }

    /// <summary>
    /// Gets or sets the upper bound
    /// </summary>
    public float UpperRange { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public bool RangeValidated { get; set; }

    /// <summary>
    /// Finalize Channel by converting string values to proper numerical values
    /// </summary>
    public void FinalizeAndValidate()
    {
        RangeValidated = true;

        UpperRangeStr = UpperRangeStr.Trim();
        LowerRangeStr = LowerRangeStr.Trim();

        if (string.IsNullOrEmpty(UpperRangeStr) || string.IsNullOrEmpty(LowerRangeStr))
        {
            SendDriverErrorMessage("Range::FinalizeAndValidate - One of the range value is null or empty please correct - range set to false.");
            RangeValidated = false;
        }
        else
        {
            float value;
            if (ValidateParameter("LowerRangeStr", LowerRangeStr, out value))
            {
                LowerRange = value;
            }

            if (ValidateParameter("UpperRangeStr", UpperRangeStr, out value))
            {
                UpperRange = value;
            }
        }
    }

    private bool ValidateParameter(string parameterName, string stringValue, out float value)
    {
        value = float.MinValue;
        try
        {
            value = Convert.ToSingle(stringValue);
            return true;
        }
        catch (FormatException)
        {
            SendDriverErrorMessage($"Exception::Range::FinalizeAndValidate - parameter {parameterName} - value {stringValue} is not in a recognizable format.");
            RangeValidated = false;
        }
        catch (OverflowException)
        {
            SendDriverErrorMessage($"Exception::Range::FinalizeAndValidate - parameter {parameterName} - value {stringValue} is outside the range of the float type.");
            RangeValidated = false;
        }
        return false;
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
    /// Return property taged with driver name if not n ull
    /// </summary>
    /// <param name="propertyIn">reason for driver exception</param>
    /// <returns>string</returns>
    private string ReturnPropertyName(string propertyIn)
    {
        return $"{_driverClientName}.{propertyIn}";
    }
}
