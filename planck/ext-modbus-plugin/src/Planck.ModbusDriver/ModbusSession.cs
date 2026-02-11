//-----------------------------------------------------------------------
// <copyright file="ModbusSession.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;
using System.Collections.Generic;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusSession : IDisposable
{
    private readonly string _driverClientName;
    private readonly ILogger _logger;

    private ModbusConfig _modbusConfig;

    private ModbusRegisterBuffer _inputRegisterBuffer;
    private ModbusRegisterBuffer _holdingRegisterBuffer;
    private ModbusRegisterBuffer _coilRegisterBuffer;
    private ModbusRegisterBuffer _discreteinputRegisterBuffer;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusSession"/> class.
    /// </summary>
    /// <param name="fileName">XML file name</param>
    /// <param name="clientnamemod">Driver client name</param>
    public ModbusSession(ModbusConfig config, string clientnamemod, ILogger logger)
    {
        _driverClientName = clientnamemod;
        _modbusConfig = config;
        _logger = logger;
        _inputRegisterBuffer = new ModbusRegisterBuffer("InputRegisterBuffer", _driverClientName);
        _holdingRegisterBuffer = new ModbusRegisterBuffer("HoldingRegisterBuffer", _driverClientName);
        _coilRegisterBuffer = new ModbusRegisterBuffer("CoilRegisterBuffer", _driverClientName);
        _discreteinputRegisterBuffer = new ModbusRegisterBuffer("DiscreteInputRegisterBuffer", _driverClientName);
    }

    /// <summary>
    /// LogError
    /// </summary>
    /// <param name="reason">error message</param>
    public void SendDriverExceptionMessage(string reason)
    {
        if (null != _logger)
        {
            _logger.LogError($"ModbusSession Error: {_driverClientName} - {reason}");
        }
    }

    /// <summary>
    /// get holding register buffer
    /// </summary>
    /// <returns>ModbusRegisterBuffer</returns>
    public ModbusRegisterBuffer GetholdingRegisterBuffer()
    {
        return _holdingRegisterBuffer;
    }

    /// <summary>
    /// get input register buffer
    /// </summary>
    /// <returns>ModbusRegisterBuffer</returns>
    public ModbusRegisterBuffer GetinputRegisterBuffer()
    {
        return _inputRegisterBuffer;
    }

    /// <summary>
    /// get input register buffer
    /// </summary>
    /// <returns>ModbusRegisterBuffer</returns>
    public ModbusRegisterBuffer GetcoilRegisterBuffer()
    {
        return _coilRegisterBuffer;
    }

    /// <summary>
    /// get input register buffer
    /// </summary>
    /// <returns>ModbusRegisterBuffer</returns>
    public ModbusRegisterBuffer GetdiscreteinputRegisterBuffer()
    {
        return _discreteinputRegisterBuffer;
    }

    /// <summary>
    /// Retrieve the list of all channels
    /// </summary>
    /// <returns>IList</returns>
    public IList<Equipment> GetAllEquipments()
    {
        return _modbusConfig.Equipments;
    }

    /// <summary>
    /// Clear the configuration
    /// </summary>
    public void ClearConfiguration()
    {
        ClearSession();
    }

    /// <summary>
    /// Retrieve the modbus configuration
    /// </summary>
    /// <returns>ModbusConfig</returns>
    public ModbusConfig GetModbusConf()
    {
        return _modbusConfig;
    }
      
    public void ResetCounters()
    {
        if ((null != _modbusConfig) &&
            (_modbusConfig.PollSetConfig.Count > 0))
        {
            for (int i = 0; i < _modbusConfig.PollSetConfig.Count; i++)
            {
                if (null != _modbusConfig.PollSetConfig[i])
                {
                    _modbusConfig.PollSetConfig[i].ResetCounters();
                }
            }
        }
    }

    /// <summary>
    /// Clear items
    /// </summary>
    private void ClearSession()
    {
        if (null != _modbusConfig)
        {
            _modbusConfig.Clear();
        }
        _holdingRegisterBuffer = null;
        _inputRegisterBuffer = null;
        _coilRegisterBuffer = null;
        _discreteinputRegisterBuffer = null;
        _modbusConfig = null;
    }

    #region IDisposable
    ~ModbusSession()
    {
        Dispose(false);
    }

    /// <summary>
    /// Dispose method because it uses object inheriting from IDisposable
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Dispose method because it uses object inheriting from IDisposable
    /// </summary>
    /// <param name="disposing">Disposing true or false</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _modbusConfig = null;
        }
    }
    #endregion
}
