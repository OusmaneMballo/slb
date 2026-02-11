//-----------------------------------------------------------------------
// <copyright file="ModbusRegisterBuffer.cs" company="Schlumberger">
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

public class ModbusRegisterBuffer
{
    private const ushort MaximumRegisterNumber = 65535;

    private readonly string _driverClientName;
    private readonly string _regType;
    private readonly ModbusServerMessage _modbusServer;
    private readonly long[] _registerDateAndTime;
    private readonly ushort[] _registerValue;
    private readonly long[] _registerDateAndTimeCloned;
    private readonly ushort[] _registerValueCloned;
    private readonly object _objectLockSet = new object();
    private readonly object _objectLockGet = new object();

    private bool _pollsetread = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusRegisterBuffer"/> class.
    /// </summary>
    /// <param name="type">register type</param>
    /// <param name="driverclientname">Driver client name</param>
    public ModbusRegisterBuffer(string type, string driverclientname)
    {
        if (string.IsNullOrEmpty(type)) throw new ArgumentNullException(nameof(type));
        if (string.IsNullOrEmpty(driverclientname)) throw new ArgumentNullException(nameof(driverclientname));

        _driverClientName = driverclientname;
        _modbusServer = new ModbusServerMessage("ModbusRegisterBuffer");

        _regType = type;
        _registerDateAndTime = new long[MaximumRegisterNumber];
        _registerValue = new ushort[MaximumRegisterNumber];
        _registerDateAndTimeCloned = new long[MaximumRegisterNumber];
        _registerValueCloned = new ushort[MaximumRegisterNumber];

        for (ushort index = 0; index < MaximumRegisterNumber; index++)
        {
            _registerDateAndTime[index] = CurrentmilliSecond.Millis;
            _registerValue[index] = 0;
        }
    }

    /// <summary>
    /// Set register value
    /// </summary>
    /// <param name="time">time</param>
    /// <param name="startAddress">start Address</param>
    /// <param name="numInputs">length</param>
    /// <param name="values">values</param>
    /// <returns>bool</returns>
    public bool SetRegisterValue(long time, ushort startAddress, ushort numInputs, ushort[] values)
    {
        bool returnValue = false;

        lock (_objectLockSet)
        {
            // Check if overwritten and send an event
            if (!_pollsetread)
            {
                SendDriverErrorMessage("Poll set overwritten");
            }

            try
            {
                if ((startAddress + numInputs) < MaximumRegisterNumber)
                {
                    for (ushort i = 0; i < numInputs; i++)
                    {
                        var index = i + startAddress;
                        this._registerDateAndTime[index] = time;
                        this._registerValue[index] = values[i];
                    }
                }
            }
            catch (Exception ex)
            {
                SendDriverErrorMessage($"{_regType} Exception::ModbusRegisterBuffer::SetRegisterValue - Exception: {ex}");
            }
        }

        _pollsetread = false;

        return returnValue;
    }

    /// <summary>
    /// Set register value
    /// </summary>
    /// <param name="time">time</param>
    /// <param name="startAddress">start Address</param>
    /// <param name="numInputs">length</param>
    /// <param name="values">values</param>
    /// <returns>bool</returns>
    public bool SetRegisterValue(long time, ushort startAddress, ushort numInputs, byte[] values)
    {
        bool returnValue = false;

        lock (_objectLockSet)
        {
            if (!_pollsetread)
            {
                SendDriverErrorMessage("Poll set overwritten");
            }

            try
            {
                if ((startAddress + numInputs) < MaximumRegisterNumber)
                {
                    for (ushort i = 0; i < numInputs / 2; i++)
                    {
                        var newArray = new[] { values[2 * i], values[(2 * i) + 1] };
                        var index = i + startAddress;

                        this._registerDateAndTime[index] = time;

                        this._registerValue[index] = BitConverter.ToUInt16(newArray, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                SendDriverErrorMessage($"{_regType} Exception::ModbusRegisterBuffer::SetRegisterValue - Exception: {ex}");
            }

            _pollsetread = false;
        }

        return returnValue;
    }

    /// <summary>
    /// Clone  register value
    /// </summary>
    public void CloneRegisterValue()
    {
        lock (_objectLockSet)
        {
            lock (_objectLockGet)
            {
                Array.Copy(_registerDateAndTime, _registerDateAndTimeCloned, _registerDateAndTimeCloned.Length);
                Array.Copy(_registerValue, _registerValueCloned, _registerValueCloned.Length);
            }
        }
    }

    /// <summary>
    /// Get register value
    /// </summary>
    /// <param name="millis">time</param>
    /// <param name="pinstartadd">start Address</param>
    /// <param name="dataType"> data type</param>
    /// <param name="byteArray">return values</param>
    /// <returns>bool</returns>
    public bool GetRegisterValue(ref long millis, ushort pinstartadd, ushort dataType, ref byte[] byteArray)
    {
        bool returnValue = false;
        lock (_objectLockGet)
        {
            try
            {
                if (pinstartadd >= MaximumRegisterNumber)
                {
                    SendDriverErrorMessage("Invalid register buffer copy operation.");
                    return false;
                }

                millis = this._registerDateAndTimeCloned[pinstartadd];
                switch(dataType)
                {
                    case (ushort)ModbusDataType.Coil:
                        // 2 bytes - 1 register
                        Buffer.BlockCopy(this._registerValueCloned, (pinstartadd * 2), byteArray, 0, 1);
                        break;
                    case (ushort)ModbusDataType.Int16:
                    case (ushort)ModbusDataType.Int16SB:
                    case (ushort)ModbusDataType.UInt16:
                    case (ushort)ModbusDataType.UInt16SB:
                        // 2 bytes - 1 register
                        Buffer.BlockCopy(this._registerValueCloned, (pinstartadd * 2), byteArray, 0, 2);
                        break;
                    case (ushort)ModbusDataType.UInt32:
                    case (ushort)ModbusDataType.UInt32SW:
                    case (ushort)ModbusDataType.UInt32SB:
                    case (ushort)ModbusDataType.Int32:
                    case (ushort)ModbusDataType.Int32SW:
                    case (ushort)ModbusDataType.Int32SB:
                    case (ushort)ModbusDataType.Float:
                    case (ushort)ModbusDataType.FloatSW:
                    case (ushort)ModbusDataType.FloatSB:
                        // 4 bytes - 2 registers
                        byteArray = ModbusDriverUtility.UnpackRegisterToByte(this._registerValueCloned, pinstartadd, 2);
                        break;
                    case (ushort)ModbusDataType.Double:
                    case (ushort)ModbusDataType.Int64:
                    case (ushort)ModbusDataType.UInt64:
                        // 8 bytes - 4 registers
                        byteArray = ModbusDriverUtility.UnpackRegisterToByte(this._registerValueCloned, pinstartadd, 4);
                        break;
                }              
                returnValue = true;
            }
            catch (Exception e)
            {
                SendDriverErrorMessage(e.Message);
            }
            _pollsetread = true;
        }

        return returnValue;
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
