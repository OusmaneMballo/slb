// <copyright file="Equipment.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System.Collections.Generic;

namespace Slb.Planck.Modbus.ModbusDriver;

/// <summary>
/// Channel class
/// </summary>
public class Equipment
{
    /// <summary>
    /// list of all channels
    /// </summary>
    private readonly IList<Channel> _allChannels;

    /// <summary>
    /// Initializes a new equipment
    /// </summary>
    public Equipment()
    {
        _allChannels = new List<Channel>();
    }

    /// <summary>
    /// Gets or sets the EquipmentName
    /// </summary>
    public string EquipmentName { get; set; }

    /// <summary>
    /// Gets or sets Type
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// Gets or sets SerialNumber
    /// </summary>
    public string SerialNumber { get; set; }

    /// <summary>
    /// Gets or sets Version
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// Gets or sets Status
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// Retrieve the list of all channels
    /// </summary>
    /// <returns>IList</returns>
    public IList<Channel> GetAllChannels()
    {
        return _allChannels;
    }
}
