//-----------------------------------------------------------------------
// <copyright file="DriverAndModbusCounters.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Slb.Planck.Modbus.ModbusDriver;

public class DriverAndModbusCounters
{
    /// <summary>
    /// constructor
    /// </summary>
    public DriverAndModbusCounters()
    {
        this.ReadTransmit = 0;
        this.ReadReceived = 0;
        this.WriteTransmit = 0;
        this.WriteReceived = 0;
        this.ModbusException = 0;
        this.TcpDisconnection = 0;
        this.DriverException = 0;
        this.Overwritten = 0;
        this.RatioAnswerOverQuestion = 0;
    }

    /// <summary>
    /// Gets or sets modbus transmit counter
    /// </summary>
    public ulong ReadTransmit { get; set; }

    /// <summary>
    /// Gets or sets modbus received counter
    /// </summary>
    public ulong ReadReceived { get; set; }

    /// <summary>
    /// Gets or sets the modbus exception counter
    /// </summary>
    public ulong ModbusException { get; set; }

    /// <summary>
    /// Gets or sets the modbus disconnection
    /// </summary>
    public ulong TcpDisconnection { get; set; }

    /// <summary>
    /// Gets or sets the modbus disconnection
    /// </summary>
    public ulong DriverException { get; set; }

    /// <summary>
    /// Gets or sets the modbus disconnection
    /// </summary>
    public ulong Overwritten { get; set; }

    /// <summary>
    /// Gets or sets the modbus disconnection
    /// </summary>
    public ulong WriteTransmit { get; set; }

    /// <summary>
    /// Gets or sets the modbus disconnection
    /// </summary>
    public ulong WriteReceived { get; set; }

    /// <summary>
    /// Gets or sets the Ratio Answer Over Question in percent
    /// </summary>
    public ulong RatioAnswerOverQuestion { get; set; }
}

