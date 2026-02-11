//-----------------------------------------------------------------------
// <copyright file="ModbusDataEventArgs.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusDataEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDataEventArgs"/> class.
    /// </summary>
    /// <param name="propertyName">Property name</param>
    /// <param name="reason">reason</param>
    /// <param name="utcNow">utcNow</param>
    /// <param name="pollIdentifier">pollIdentifier</param>
    public ModbusDataEventArgs(string propertyName, object reason, object utcNow, object pollIdentifier)
    {
        this.PropertyName = propertyName;
        this.UtcNow = utcNow;
        this.Reason = reason;
        this.PollIdentifier = pollIdentifier;
    }

    /// <summary>
    /// Gets property name
    /// </summary>
    public string PropertyName { get; internal set; }

    /// <summary>
    /// Gets utc time
    /// </summary>
    public object UtcNow { get; internal set; }

    /// <summary>
    /// Gets Reason
    /// </summary>
    public object Reason { get; internal set; }

    /// <summary>
    /// Gets poll identifier
    /// </summary>
    public object PollIdentifier { get; internal set; }
}
