//-----------------------------------------------------------------------
// <copyright file="ModbusExceptionEventArgs.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;

namespace Slb.Planck.Modbus.ModbusDriver;

/// <summary>
/// ModbusExceptionEventArgs class
/// </summary>
public class ModbusExceptionEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusExceptionEventArgs"/> class.
    /// </summary>
    /// <param name="propertyName">Property name</param>
    /// <param name="reason">reason</param>
    /// <param name="utcNow">utcNow</param>
    public ModbusExceptionEventArgs(string propertyName, object reason, object utcNow)
    {
        this.PropertyName = propertyName;
        this.UtcNow = utcNow;
        this.Reason = reason;
    }

    /// <summary>
    /// Gets property name
    /// </summary>
    public string PropertyName { get; internal set; }

    /// <summary>
    /// Gets utcnow
    /// </summary>
    public object UtcNow { get; internal set; }

    /// <summary>
    /// Gets reason
    /// </summary>
    public object Reason { get; internal set; }
}
