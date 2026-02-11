//-----------------------------------------------------------------------
// <copyright file="PollSet.cs" company="Schlumberger">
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

public class PollSet
{
    private readonly ModbusServerMessage _modbusServer;
    private readonly string _driverClientName;

    /// <summary>
    /// Initializes a new instance of the <see cref="PollSet"/> class.
    /// </summary>
    /// <param name="driverClientName">Modbus configuration</param>
    public PollSet(string driverClientName)
    {
        if (string.IsNullOrEmpty(driverClientName)) throw new ArgumentNullException(nameof(driverClientName));

        _driverClientName = driverClientName;
        _modbusServer = new ModbusServerMessage("Poll Set definition");

        PollValidated = false;
        PollRateStr = string.Empty;
        StartAddressStr = string.Empty;
        LengthStr = string.Empty;
        ModbusFunctionCodeStr = string.Empty;
        PollRateStr = string.Empty;
        PhaseStr = string.Empty;
        UuidStr = string.Empty;
        SlaveIdStr = string.Empty;

        PollState = PollerState.Stopped;

        ResetCounters();
    }

    /// <summary>
    /// Gets or sets the start address
    /// </summary>
    public string StartAddressStr { get; set; }

    /// <summary>
    /// Gets or sets the start address
    /// </summary>
    public ushort StartAddress { get; set; }

    /// <summary>
    /// Gets or sets the length
    /// </summary>
    public string LengthStr { get; set; }

    /// <summary>
    /// Gets or sets the length
    /// </summary>
    public ushort Length { get; set; }

    /// <summary>
    /// Gets or sets the Modbus Function Code
    /// </summary>
    public string ModbusFunctionCodeStr { get; set; }

    /// <summary>
    /// Gets or sets the Modbus Function Code
    /// </summary>
    public ushort ModbusFunctionCode { get; set; }

    /// <summary>
    /// Gets or sets the Poll Rate
    /// </summary>
    public string PollRateStr { get; set; }

    /// <summary>
    /// Gets or sets the Poll Rate (millisecond)
    /// </summary>
    public int PollRate { get; set; }

    /// <summary>
    /// Gets or sets the PhaseStr
    /// </summary>
    public string PhaseStr { get; set; }

    /// <summary>
    /// Gets or sets the Phase millisecond
    /// </summary>
    public int Phase { get; set; }

    /// <summary>
    /// SlaveIdStr from the XML
    /// </summary>
    public string SlaveIdStr { get; set; }

    /// <summary>
    /// value generated from SlaveIdStr
    /// </summary>
    public byte SlaveId { get; set; }

    /// <summary>
    /// Gets or sets the number of transmit
    /// </summary>
    public ulong Transmit { get; private set; }

    /// <summary>
    /// Gets or sets the number of received
    /// </summary>
    public ulong Received { get; private set; }

    /// <summary>
    /// Gets or sets the number of transmit
    /// </summary>
    public ulong WriteTransmit { get; private set; }

    /// <summary>
    /// Gets or sets the number of received
    /// </summary>
    public ulong WriteReceived { get; private set; }

    /// <summary>
    /// Gets or sets the modbus exception
    /// </summary>
    public ulong ModbusException { get; private set; }

    /// <summary>
    /// Gets or sets the Tcp disconnection
    /// </summary>
    public ulong TcpDisconnection { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public ulong Overwritten { get; set; }

    /// <summary>
    /// Gets or sets the UuidStr
    /// </summary>
    public string UuidStr { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public bool PollValidated { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is validated
    /// </summary>
    public PollerState PollState { get; set; }

    /// <summary>
    /// The method which fires the Data Event
    /// </summary>
    public void PausePollSet()
    {
        if (PollState == PollerState.Running)
        {
            PollState = PollerState.Paused;
        }
    }

    /// <summary>
    /// The method which fires the Data Event
    /// </summary>
    public void ResumePollSet()
    {
        if (PollState == PollerState.Paused)
        {
            PollState = PollerState.Running;
        }
    }

    /// <summary>
    /// The method which fires the Data Event
    /// </summary>
    public void StopPollSet()
    {
        PollState = PollerState.Stopped;
    }

    /// <summary>
    /// Finalize pollset by converting string values to proper numerical values
    /// </summary>
    /// <param name="modbusconf">Modbus configuration</param>
    public void FinalizeAndValidate(ModbusConfig modbusconf)
    {
        PollValidated = true;
        ValidatePollRate(modbusconf.PollFrequency);
        ValidateStartAddress();
        ValidateLength();
        ValidateFunctionCode();

        ValidatePhase(modbusconf.Phase);
        ValidateSlaveId();
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementTransmitCounter()
    {
        this.Transmit = this.Transmit + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementReceivedCounter()
    {
        this.Received = this.Received + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementWriteTransmitCounter()
    {
        this.Transmit = this.Transmit + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementWriteReceivedCounter()
    {
        this.Received = this.Received + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementModbusExceptionCounter()
    {
        this.ModbusException = this.ModbusException + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementTcpDisconnectionCounter()
    {
        this.TcpDisconnection = this.TcpDisconnection + 1;
    }

    /// <summary>
    /// Increment Transmit  <see cref="PollSet"/> class.
    /// </summary>
    public void IncrementPollSetOverWrttenCounter()
    {
        this.Overwritten = this.Overwritten + 1;
    }

    /// <summary>
    /// Reset counters <see cref="PollSet"/> class.
    /// </summary>
    public void ResetCounters()
    {
        this.Transmit = 0;
        this.Received = 0;
        this.WriteTransmit = 0;
        this.WriteReceived = 0;
        this.ModbusException = 0;
        this.TcpDisconnection = 0;
        this.Overwritten = 0;
    }

    private void ValidatePollRate(uint defaultPollFrequency)
    {
        if (string.IsNullOrWhiteSpace(PollRateStr))
        {
            // set pollrate to zero - this gives the hand to the application to change it
            PollRate = (int)defaultPollFrequency;
            SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Null or empty pollrate - will be set to default {PollRate}.");
        }
        else
        {
            // convert PollRateStr string into PollRate int millisecond
            PollRateStr = PollRateStr.Trim();
            int pollRate;
            if (Int32.TryParse(PollRateStr, out pollRate))
            {
                // Check poll rate should be positif
                if (pollRate <= 0)
                {
                    PollRate = Convert.ToInt32(defaultPollFrequency);
                    SendDriverInfoMessage($"PollSet::FinalizeAndValidate - PollRate cannot be 0 or negative. set to default {PollRate}.");
                }
                else
                {
                    // parsing attempt was successful
                    PollRate = Convert.ToInt32(pollRate);
                }
            }
            else
            {
                PollRate = Convert.ToInt32(defaultPollFrequency);
                SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Invalid PollRate value ({PollRateStr}) set to default {PollRate}.");
            }
        }
    }

    private void ValidateStartAddress()
    {
        if (string.IsNullOrWhiteSpace(StartAddressStr))
        {
            SendDriverErrorMessage("PollSet::FinalizeAndValidate - Null or empty start address - pollset not validated");
            PollValidated = false;
        }
        else
        {
            StartAddressStr = StartAddressStr.Trim();
            try
            {
                StartAddress = Convert.ToUInt16(StartAddressStr);
            }
            catch (FormatException)
            {
                SendDriverErrorMessage($"PollSet::FinalizeAndValidate -  StartAddressStr value ({StartAddressStr}) is unvalid");
                PollValidated = false;
            }
            catch (OverflowException)
            {
                SendDriverErrorMessage($"Exception::PollSet::FinalizeAndValidate - StartAddress value ({StartAddressStr}) is out of range of UInt16.");
                PollValidated = false;
            }
        }
    }

    private void ValidateLength()
    {
        if (string.IsNullOrWhiteSpace(LengthStr))
        {
            SendDriverErrorMessage("PollSet::FinalizeAndValidate - Null or empty poll length address - pollset not validated");
            PollValidated = false;
        }
        else
        {
            LengthStr = LengthStr.Trim();
            try
            {
                Length = Convert.ToUInt16(LengthStr);
            }
            catch (FormatException)
            {
                SendDriverErrorMessage($"PollSet::FinalizeAndValidate -  LengthStr value ({LengthStr}) is unvalid");
                PollValidated = false;
            }
            catch (OverflowException)
            {
                SendDriverErrorMessage($"Exception::PollSet::FinalizeAndValidate - LengthStr value ({LengthStr}) is out of range of UInt16.");
                PollValidated = false;
            }
        }
    }

    private void ValidateFunctionCode()
    {
        if (string.IsNullOrWhiteSpace(ModbusFunctionCodeStr))
        {
            SendDriverErrorMessage("PollSet::FinalizeAndValidate - Null or empty modbus function code - pollset not validated");
            PollValidated = false;
        }
        else
        {
            ModbusFunctionCodeStr = ModbusFunctionCodeStr.Trim();
            ModbusFunctionCode = Convert.ToUInt16(ModbusFunctionCodeStr);
            try
            {
                ModbusFunctionCode = Convert.ToUInt16(ModbusFunctionCodeStr);
                // check modbus function code
                if (!(ModbusFunctionCode == 1 || ModbusFunctionCode == 2 || ModbusFunctionCode == 3 || ModbusFunctionCode == 4))
                {
                    SendDriverErrorMessage($"PollSet::FinalizeAndValidate - ModbusFunctionCode ({ModbusFunctionCodeStr}) not supported.");
                    PollValidated = false;
                }
            }
            catch (FormatException)
            {
                SendDriverErrorMessage($"PollSet::FinalizeAndValidate - The ModbusFunctionCode value ({ModbusFunctionCodeStr}) is unvalid");
                PollValidated = false;
            }
            catch (OverflowException)
            {
                SendDriverErrorMessage($"Exception::PollSet::FinalizeAndValidate - ModbusFunctionCode is outside the range of the UInt16 type ({ModbusFunctionCodeStr}).");
                PollValidated = false;
            }
        }
    }

    private void ValidatePhase(uint defaultPhase)
    {
        // convert Phase string into Phase int millisecond
        if (string.IsNullOrWhiteSpace(PhaseStr))
        {
            Phase = Convert.ToInt32(defaultPhase);
            SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Null phase set to {Phase} msec.");
        }
        else
        {
            PhaseStr = PhaseStr.Trim();
            int phase;
            if (Int32.TryParse(PhaseStr, out phase))
            {
                // Check poll rate should be positif or null
                if (phase <= 0)
                {
                    Phase = Convert.ToInt32(defaultPhase);
                    SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Negative phase value ({phase}) set to default {Phase} msec.");
                }
                else
                {
                    // parsing attempt was successful
                    Phase = Convert.ToInt32(phase);
                }
            }
            else
            {
                Phase = Convert.ToInt32(defaultPhase);
                SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Invalid phase value ({PhaseStr}) set to default {Phase} msec.");
            }
        }
    }

    private void ValidateSlaveId()
    {
        const byte defaultSlaveID = 1;
        if (string.IsNullOrWhiteSpace(SlaveIdStr))
        {
            SlaveIdStr = "1";
        }

        SlaveIdStr = SlaveIdStr.Trim();
        byte slaveId;
        if (byte.TryParse(SlaveIdStr, out slaveId))
        {
            // Check poll rate should be positif or null
            if (slaveId == 0)
            {
                SlaveId = defaultSlaveID;
                SendDriverInfoMessage($"PollSet::FinalizeAndValidate - invalid SlaveId value ({slaveId}) set to default {SlaveId}");
            }
            else
            {
                // parsing attempt was successful
                SlaveId = Convert.ToByte(slaveId);
            }
        }
        else
        {
            SlaveId = defaultSlaveID;
            SendDriverInfoMessage($"PollSet::FinalizeAndValidate - Invalid SlaveId value ({SlaveIdStr}) set to default {SlaveId}.");
        }
    }

    /// <summary>
    /// Where driver exception message is generated it is also logged to Nlog
    /// </summary>
    /// <param name="reason">reason for driver exception</param>
    private void SendDriverErrorMessage(string reason)
    {
        string propertyName = ReturnPropertyName("DriverException");

        MessageDriverException messageException = new MessageDriverException()
        {
            PropertyName = propertyName,
            Reason = reason,
            UtcNow = DateTime.UtcNow
        };
        _modbusServer.PublishEvent<ChannelDriverException, MessageDriverException>(new ChannelDriverException(), messageException);
        Debug.WriteLine($"[DRV] {propertyName} - {reason}");
    }

    /// <summary>
    /// Where driver Info message is generated it is also logged 
    /// </summary>
    /// <param name="reason">reason for driver exception</param>
    private void SendDriverInfoMessage(string reason)
    {
        string propertyName = ReturnPropertyName("DriverInformation");

        MessageDriverInformation messageInformation = new MessageDriverInformation()
        {
            PropertyName = propertyName,
            Reason = reason,
            UtcNow = DateTime.UtcNow
        };
        _modbusServer.PublishEvent<ChannelDriverInformation, MessageDriverInformation>(new ChannelDriverInformation(), messageInformation);
        Debug.WriteLine($"[DRV] {propertyName} - {reason}");
    }

    /// <summary>
    /// Return property taged with driver name
    /// </summary>
    /// <param name="propertyIn">reason for driver exception</param>
    /// <returns>string</returns>
    private string ReturnPropertyName(string propertyIn)
    {
        return $"{_driverClientName}.{propertyIn}";
    }
}

