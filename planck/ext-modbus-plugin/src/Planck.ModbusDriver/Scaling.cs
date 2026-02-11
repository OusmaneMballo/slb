// <copyright file="Scaling.cs" company="Schlumberger">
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

public class Scaling
{
    private readonly ModbusServerMessage _modbusServer;
    private readonly string _driverClientName;

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    /// <param name="driverclientname">driver client name</param>
    public Scaling(string driverclientname)
    {
        if (string.IsNullOrEmpty(driverclientname)) throw new ArgumentNullException(nameof(driverclientname));

        _driverClientName = driverclientname;
        _modbusServer = new ModbusServerMessage("Scaling  Set");

        ProcessMaxStr = string.Empty;
        CurrentMaxStr = string.Empty;
        ProcessMinStr = string.Empty;
        CurrentMinStr = string.Empty;
        ScalingValidated = false;
    }

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    public string ProcessMaxStr { get; set; }

    /// <summary>
    /// Gets or sets the start modbus address
    /// </summary>
    public string CurrentMaxStr { get; set; }

    /// <summary>
    /// Gets or sets the modbus type
    /// </summary>
    public string ProcessMinStr { get; set; }

    /// <summary>
    /// Gets or sets the scaling
    /// </summary>
    public string CurrentMinStr { get; set; }

    /// <summary>
    /// Gets or sets the Channel name
    /// </summary>
    public float ProcessMax { get; set; }

    /// <summary>
    /// Gets or sets the start modbus address
    /// </summary>
    public float CurrentMax { get; set; }

    /// <summary>
    /// Gets or sets the modbus type
    /// </summary>
    public float ProcessMin { get; set; }

    /// <summary>
    /// Gets or sets the scaling
    /// </summary>
    public float CurrentMin { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public bool ScalingValidated { get; set; }

    /// <summary>
    /// Finalize Channel by converting string values to proper numerical values
    /// </summary>
    public void FinalizeAndValidate()
    {
        ScalingValidated = true;

        CurrentMaxStr = CurrentMaxStr.Trim();
        ProcessMaxStr = ProcessMaxStr.Trim();
        CurrentMinStr = CurrentMinStr.Trim();
        ProcessMinStr = ProcessMinStr.Trim();

        if (string.IsNullOrEmpty(CurrentMaxStr) || string.IsNullOrEmpty(ProcessMaxStr) || string.IsNullOrEmpty(CurrentMinStr) || string.IsNullOrEmpty(ProcessMinStr))
        {
            SendDriverErrorMessage("Scaling::FinalizeAndValidate - One of the scaling value is null or empty please correct - scaling set to false.");
            ScalingValidated = false;
        }
        else
        {
            float value;
            if (ValidateParameter("CurrentMinStr", CurrentMinStr, out value))
            {
                CurrentMin = value;
            }

            if (ValidateParameter("CurrentMaxStr", CurrentMaxStr, out value))
            {
                CurrentMax = value;
            }

            if (ValidateParameter("ProcessMinStr", ProcessMinStr, out value))
            {
                ProcessMin = value;
            }

            if (ValidateParameter("ProcessMaxStr", ProcessMaxStr, out value))
            {
                ProcessMax = value;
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
            SendDriverErrorMessage($"Exception::Scaling::FinalizeAndValidate - parameter {parameterName} - value {stringValue} is not in a recognizable format.");
            ScalingValidated = false;
        }
        catch (OverflowException)
        {
            SendDriverErrorMessage($"Exception::Scaling::FinalizeAndValidate - parameter {parameterName} - value {stringValue} is outside the range of the float type.");
            ScalingValidated = false;
        }
        return false;
    }

    /// <summary>
    /// Where driver exception message is generated it is also logged to Nlog
    /// </summary>
    /// <param name="reason">reason for driver exception</param>
    private void SendDriverErrorMessage(string reason)
    {
        string propertyNamestring = ReturnPropertyName("DriverException");
        MessageDriverException messageException = new MessageDriverException()
        {
            PropertyName = propertyNamestring,
            Reason = reason,
            UtcNow = DateTime.UtcNow
        };

        _modbusServer.PublishEvent<ChannelDriverException, MessageDriverException>(new ChannelDriverException(), messageException);
        Debug.WriteLine($"[DRV] {propertyNamestring} - {reason}");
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
