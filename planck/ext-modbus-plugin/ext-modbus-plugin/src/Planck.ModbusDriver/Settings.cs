//-----------------------------------------------------------------------
// <copyright file="Settings.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Slb.Planck.Modbus.ModbusDriver;

public struct Settings
{
    /// <summary>
    /// type
    /// </summary>
    [SuppressMessage("SonarQube", "S1104:Fields should not have public accessibility", Justification = "Basic structure")]
    public string Type;

    /// <summary>
    /// properties
    /// </summary>
    [SuppressMessage("SonarQube", "S1104:Fields should not have public accessibility", Justification = "Basic structure")]
    public Hashtable Properties;

    /// <summary>
    /// children
    /// </summary>
    [SuppressMessage("SonarQube", "S1104:Fields should not have public accessibility", Justification = "Basic structure")]
    public Settings[] ChildSettings;
}
