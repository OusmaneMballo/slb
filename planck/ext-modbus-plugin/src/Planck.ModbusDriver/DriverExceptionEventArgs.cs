//-----------------------------------------------------------------------
// <copyright file="DriverExceptionEventArgs.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;

namespace Slb.Planck.Modbus.ModbusDriver;

public class DriverExceptionEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DriverExceptionEventArgs"/> class.
    /// </summary>
    /// <param name="propertyName">Property name</param>
    /// <param name="reason">reason</param>
    /// <param name="utcNow">tucnow</param>
    public DriverExceptionEventArgs(string propertyName, object reason, object utcNow)
    {
        this.PropertyName = propertyName;
        this.UtcNow = utcNow;
        this.Reason = reason;
    }

    /// <summary>
    /// Gets  property name
    /// </summary>
    public string PropertyName { get; internal set; }

    /// <summary>
    /// Gets  UTC time
    /// </summary>
    public object UtcNow { get; internal set; }

    /// <summary>
    /// Gets  reason
    /// </summary>
    public object Reason { get; internal set; }
}

