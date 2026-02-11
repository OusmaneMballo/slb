// <copyright file="ChannelValue.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Slb.Planck.Modbus.ModbusDriver;

public class ChannelValue
{
    /// <summary>
    /// Gets or sets the start modbus address
    /// </summary>
    public ushort ModbusAddress { get; set; }

    /// <summary>
    /// Gets or sets the modbus type
    /// </summary>
    public ushort ModbusDataType { get; set; }

    /// <summary>
    /// Gets or sets the scaling
    /// </summary>
    public ushort Scaling { get; set; }

    /// <summary>
    /// Gets or sets the equipment parent
    /// </summary>
    public string ChannelParent { get; set; }
}
