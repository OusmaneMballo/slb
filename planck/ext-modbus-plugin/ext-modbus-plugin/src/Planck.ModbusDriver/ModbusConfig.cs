//-----------------------------------------------------------------------
// <copyright file="ModbusConfig.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System.Collections.Generic;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusConfig
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusConfig"/> class.
    /// </summary>
    public ModbusConfig()
    {
        IpAddress = "127.0.0.1";

        TcpIpPort = 502;

        Retries = 3;

        // all times in milliseconds
        RespondTimeout = 1000;
        WaitToRetryMilliseconds = 2000;
        PollFrequency = 1000;
        Phase = 100;
        RetryOnOldResponseThreshold = 0; // default value from NModbus project

        PollSetConfig = new List<PollSet>();
        Equipments = new List<Equipment>();
    }

    /// <summary>
    /// Gets or sets the tcpipPort
    /// </summary>
    public int TcpIpPort { get; set; }

    /// <summary>
    /// Gets or sets the ipAddress
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// Gets or sets modbus respond timeout
    /// </summary>
    public uint RespondTimeout { get; set; }

    /// <summary>
    /// Gets or sets modbus retry
    /// </summary>
    public uint Retries { get; set; }

    /// <summary>
    /// Gets or sets wait retry
    /// </summary>
    public uint WaitToRetryMilliseconds { get; set; }

    /// <summary>
    /// Gets or sets poll Frequency
    /// </summary>
    public uint PollFrequency { get; set; }

    /// <summary>
    /// Gets or sets Phase
    /// </summary>
    public uint Phase { get; set; }


    public uint RetryOnOldResponseThreshold { get; set; }

    /// <summary>
    /// List of PollSet
    /// </summary>        
    public IList<PollSet> PollSetConfig { get; set; }

    /// <summary>
    /// List of Equipment
    /// </summary>        
    public IList<Equipment> Equipments { get; set; }

    /// <summary>
    /// Empty PollSet & Equipments lists
    /// </summary>
    public void Clear()
    {
        if (null != PollSetConfig)
        {
            PollSetConfig.Clear();
        }

        if (null != Equipments)
        {
            Equipments.Clear();
        }
    }
}
