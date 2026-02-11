//-----------------------------------------------------------------------
// <copyright file="ModbusDriver.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential,
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure,
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger.
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.IModbusPackage;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusDriver : IDisposable
{
    private readonly object lockObjMultipleData = new object();
    private readonly object lockObjResetCounter = new object();
    private readonly object lockObjPollActivation = new object();

    private readonly ILogger _logger;

    private readonly string _driverClientName;
    private readonly ModbusServerMessage _modbusServer;

    private readonly string _tcpIpAddress;
    private readonly ushort _tcpIpPort;

    private ModbusSession _modbusSession;
    private ModbusPoll _modbusPoll;
    private ModbusConfig _modbusDefaultConfiguration;
    private ulong _driverExceptionCount = 0;

    // disposable implementation because disposable object is called (this.modbusDriver)
    private bool _disposed = false; // to detect redundant calls

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDriver"/> class.
    /// </summary>
    /// <param name="driverClientName">name for log system</param>
    /// <param name="logger">the Planck logger</param>
    /// <param name="logDriver">if true NModbus layer will speak</param>
    public ModbusDriver(
        string tcpIpAddress,
        ushort tcpIpPort,
        string driverClientName,
        ILogger logger,
        bool logDriver)
    {
        _tcpIpAddress = tcpIpAddress;
        _tcpIpPort = tcpIpPort;
        _driverClientName = driverClientName;
        _logger = logger;

        _modbusPoll = new ModbusPoll(this, logger, logDriver);

        _modbusServer = new ModbusServerMessage(driverClientName);
        _modbusDefaultConfiguration = new ModbusConfig();

        var eventAggregator = ModbusEventAggregator.CreateInstance();
        try
        {
            eventAggregator.Subscribe<ChannelData, MessageModbusData>((channelData) => { this.ProcessDataEvent(channelData); });
            eventAggregator.Subscribe<ChannelModbusException, MessageModbusException>((channelException) => { this.ProcessModbusExceptionEvent(channelException); });
            eventAggregator.Subscribe<ChannelDriverException, MessageDriverException>((driverException) => { this.ProcessDriverExceptionEvent(driverException); });
            eventAggregator.Subscribe<ChannelDriverInformation, MessageDriverInformation>((driverInformation) => { this.ProcessDriverInformation(driverInformation); });
        }
        catch (Exception e)
        {
            SendDriverExceptionMessage($"ModbusDriver::ModbusDriver - Cannot create subscriptions {e.Message}");
        }
    }

    /// <summary>
    /// Data event
    /// </summary>
    public event EventHandler<ModbusDataEventArgs> ModbusDataReceivedEvent;

    /// <summary>
    /// Modbus  exception  event
    /// </summary>
    public event EventHandler<ModbusExceptionEventArgs> ModbusExceptionReceivedEvent;

    /// <summary>
    /// driver exception  event
    /// </summary>
    public event EventHandler<DriverExceptionEventArgs> DriverExceptionRaisedEvent;

    /// <summary>
    /// driver information  event
    /// </summary>
    public event EventHandler<DriverInformationEventArgs> DriverInformationRaisedEvent;

    public IEnumerable<Channel> Channels
    {
        get
        {
            if (_modbusSession == null)
            {
                _logger.LogError("ModbusDriver Error - session is null");
                return Enumerable.Empty<Channel>();
            }
            return _modbusSession.GetAllEquipments()?.SelectMany(equ => equ.GetAllChannels());
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDriver"/> class.
    /// </summary>
    /// <param name="e">Channel message</param>
    public void ProcessDataEvent(Channel<MessageModbusData> e)
    {
        MessageModbusData messageModbusData = e.MessageLoad;
        ExcecuteModbusDataReceived(this, new ModbusDataEventArgs(messageModbusData.PropertyName, "DataPolled", messageModbusData.UtcNow, messageModbusData.PollIdentifier));
    }

    /// <summary>
    /// The method which fires the Data Event
    /// </summary>
    /// <param name="sender">sender</param>
    /// <param name="data">data</param>
    public void ExcecuteModbusDataReceived(object sender, ModbusDataEventArgs data)
    {
        if (ModbusDataReceivedEvent != null)
        {
            var eventListeners = ModbusDataReceivedEvent.GetInvocationList();
            for (int index = 0; index < eventListeners.Length; index++)
            {
                var methodToInvoke = (EventHandler<ModbusDataEventArgs>)eventListeners[index];
                InvokeInThreadPool(methodToInvoke, data);
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDriver"/> class.
    /// </summary>
    /// <param name="e">Channel message</param>
    public void ProcessModbusExceptionEvent(Channel<MessageModbusException> e)
    {
        MessageModbusException messageModbusException = e.MessageLoad;
        ExcecuteModbusExceptionReceived(this, new ModbusExceptionEventArgs(messageModbusException.PropertyName, messageModbusException.Reason, messageModbusException.UtcNow));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDriver"/> class.
    /// </summary>
    /// <param name="e">Channel message</param>
    public void ProcessDriverExceptionEvent(Channel<MessageDriverException> e)
    {
        _driverExceptionCount = _driverExceptionCount + 1;
        MessageDriverException messageDriverException = e.MessageLoad;
        ExecuteDriverExceptionReceived(this, new DriverExceptionEventArgs(messageDriverException.PropertyName, messageDriverException.Reason, messageDriverException.UtcNow));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusDriver"/> class.
    /// </summary>
    /// <param name="e">Channel message</param>
    public void ProcessDriverInformation(Channel<MessageDriverInformation> e)
    {
        MessageDriverInformation messageDriverInformation = e.MessageLoad;
        ExecuteDriverInformationReceived(this, new DriverInformationEventArgs(messageDriverInformation.PropertyName, messageDriverInformation.Reason, messageDriverInformation.UtcNow));
    }

    /// <summary>
    /// The method which fires the Modbus Exception Event
    /// </summary>
    /// <param name="sender">sender</param>
    /// <param name="data">data</param>
    public void ExcecuteModbusExceptionReceived(object sender, ModbusExceptionEventArgs data)
    {
        // Check if there are any Subscribers
        if (ModbusExceptionReceivedEvent != null)
        {
            // Call the Event
            var eventListeners = ModbusExceptionReceivedEvent.GetInvocationList();
            for (int index = 0; index < eventListeners.Length; index++)
            {
                var methodToInvoke = (EventHandler<ModbusExceptionEventArgs>)eventListeners[index];
                InvokeInThreadPool(methodToInvoke, data);
            }
        }
    }

    /// <summary>
    /// The method which fires the Driver Information Event
    /// </summary>
    /// <param name="sender">sender</param>
    /// <param name="data">data</param>
    public void ExecuteDriverExceptionReceived(object sender, DriverExceptionEventArgs data)
    {
        // Check if there are any Subscribers
        if (DriverExceptionRaisedEvent != null)
        {
            // Call the Event
            var eventListeners = DriverExceptionRaisedEvent.GetInvocationList();
            for (int index = 0; index < eventListeners.Length; index++)
            {
                var methodToInvoke = (EventHandler<DriverExceptionEventArgs>)eventListeners[index];
                InvokeInThreadPool(methodToInvoke, data);
            }
        }
    }

    /// <summary>
    /// The method which fires the Driver information Event
    /// </summary>
    /// <param name="sender">sender</param>
    /// <param name="data">data</param>
    public void ExecuteDriverInformationReceived(object sender, DriverInformationEventArgs data)
    {
        // Check if there are any Subscribers
        if (DriverInformationRaisedEvent != null)
        {
            // Call the Event
            var eventListeners = DriverInformationRaisedEvent.GetInvocationList();
            for (int index = 0; index < eventListeners.Length; index++)
            {
                var methodToInvoke = (EventHandler<DriverInformationEventArgs>)eventListeners[index];
                InvokeInThreadPool(methodToInvoke, data);
            }
        }
    }

    /// <summary>
    /// Give a name to the driver instance for the client
    /// </summary>
    /// <returns>string</returns>
    public string GetDriverClientName()
    {
        return _driverClientName;
    }

    /// <summary>
    /// Connect to the server via the modbus library
    /// </summary>
    public void StartPollingService()
    {
        _modbusPoll.InitializePoller(_modbusSession);
        _modbusPoll.PauseModbusPoll();
        _modbusPoll.StartModbusPoll();
    }

    /// <summary>
    /// Load configuration file - driver must be stopped before for the new configuration to apply
    /// if a configuration already exists it is flushed and replaced by the new one
    /// </summary>
    /// <param name="xmlConfigFile">xml configuration file</param>
    /// <returns>bool</returns>
    public bool LoadConfiguration(string xmlConfigFile)
    {
        // First check if the driver is already configured  and running
        _modbusPoll?.StopModbusPoll();
        _modbusSession?.ClearConfiguration();

        CreateSession(xmlConfigFile);
        if (_modbusSession != null)
        {
            _modbusSession.GetModbusConf().IpAddress = _tcpIpAddress;
            _modbusSession.GetModbusConf().TcpIpPort = _tcpIpPort;
            return true;
        }

        return false;
    }

    /// <summary>
    /// To reset  global modbus counter
    /// </summary>
    public void ResetCounter()
    {
        lock (lockObjResetCounter)
        {
            _driverExceptionCount = 0;
            Task.Factory.StartNew(() =>
            {
                if (null != _modbusSession)
                {
                    _modbusSession.ResetCounters();
                }
            });
        }
    }

    /// <summary>
    /// To get pool data from uuid
    /// </summary>
    /// <param name="uuid">Unique Identifer</param>
    /// <returns>ModbusDataPoint</returns>
    public List<ModbusDataPoint> GetDatafromUuid(string uuid)
    {
        lock (lockObjMultipleData)
        {
            Task<List<ModbusDataPoint>> getDataTask = Task<List<ModbusDataPoint>>.Factory.StartNew(() =>
            {
                List<ModbusDataPoint> modbusDataPointList = new List<ModbusDataPoint>();

                var listp = ModbusDriverHelper.GetPollSetList(_modbusSession);
                if (listp.Count == 0)
                {
                    SendDriverExceptionMessage("GetDatafromUuid - Session not valid or empty");
                    return modbusDataPointList;
                }

                try
                {
                    PollSet pollset = listp.First(u => u.UuidStr == uuid);
                    var fctcode = pollset.ModbusFunctionCode;

                    if (_modbusSession.GetAllEquipments().Count <= 0)
                    {
                        SendDriverExceptionMessage($"GetDatafromUuid - No equipment in poolset {uuid}.");
                        return modbusDataPointList;
                    }

                    // Iterate on all channels for all equipment
                    for (int indx = 0; indx < _modbusSession.GetAllEquipments().Count; indx++)
                    {
                        var list = _modbusSession.GetAllEquipments()[indx].GetAllChannels();

                        bool inputRegisterCloned = false;
                        bool holdingRegisterCloned = false;
                        bool coilRegisterCloned = false;
                        bool discretinputRegisterCloned = false;

                        foreach (Channel element in list)
                        {
                            if (element.Uuid == uuid)
                            {
                                if (fctcode == 4)
                                {
                                    if (!inputRegisterCloned)
                                    {
                                        _modbusSession.GetinputRegisterBuffer().CloneRegisterValue();
                                        inputRegisterCloned = true;
                                    }

                                    ModbusDataPoint modbusDataPoint = new ModbusDataPoint(element);

                                    if (GetInputRegisterDataPoint(uuid, element, ref modbusDataPoint))
                                    {
                                        if (element.GetScaling().ScalingValidated)
                                        {
                                            // go fetch scaling factor and scale datapoint
                                            float toscaled = Convert.ToSingle(modbusDataPoint.ReadDataValue);
                                            toscaled = element.GetScaledValue(toscaled);
                                            modbusDataPoint.ReadDataValue = toscaled;
                                            modbusDataPoint.InternalCopy(modbusDataPoint);
                                        }
                                        else
                                        {
                                            modbusDataPoint.InternalCopy(modbusDataPoint);
                                        }

                                        modbusDataPointList.Add(modbusDataPoint);
                                    }
                                }
                                else if (fctcode == 3)
                                {
                                    if (!holdingRegisterCloned)
                                    {
                                        _modbusSession.GetholdingRegisterBuffer().CloneRegisterValue();
                                        holdingRegisterCloned = true;
                                    }

                                    ModbusDataPoint modbusDataPoint = new ModbusDataPoint(element);

                                    if (GetHoldingRegisterDataPoint(uuid, element, ref modbusDataPoint))
                                    {
                                        if (element.GetScaling().ScalingValidated)
                                        {
                                            // go fetch scaling factor and scale datapoint
                                            if (ModbusDriverUtility.IsNumber(modbusDataPoint.ReadDataValue))
                                            {
                                                float toscaled = Convert.ToSingle(modbusDataPoint.ReadDataValue);
                                                toscaled = element.GetScaledValue(toscaled);
                                                modbusDataPoint.ReadDataValue = toscaled;
                                                modbusDataPoint.InternalCopy(modbusDataPoint);
                                            }
                                        }
                                        else
                                        {
                                            modbusDataPoint.InternalCopy(modbusDataPoint);
                                        }

                                        modbusDataPointList.Add(modbusDataPoint);
                                    }
                                }
                                else if (fctcode == 1)
                                {
                                    if (!coilRegisterCloned)
                                    {
                                        _modbusSession.GetcoilRegisterBuffer().CloneRegisterValue();
                                        coilRegisterCloned = true;
                                    }

                                    ModbusDataPoint modbusDataPoint = new ModbusDataPoint(element);

                                    if (RegisterHelper.GetCoilRegisterDataPoint(_modbusSession, element, ref modbusDataPoint))
                                    {
                                        modbusDataPointList.Add(modbusDataPoint);
                                    }
                                }
                                else if (fctcode == 2)
                                {
                                    if (!discretinputRegisterCloned)
                                    {
                                        _modbusSession.GetdiscreteinputRegisterBuffer().CloneRegisterValue();
                                        discretinputRegisterCloned = true;
                                    }

                                    ModbusDataPoint modbusDataPoint = new ModbusDataPoint(element);

                                    if (RegisterHelper.GetDiscreteInputRegisterDataPoint(_modbusSession, element, ref modbusDataPoint))
                                    {
                                        modbusDataPointList.Add(modbusDataPoint);
                                    }
                                }
                                else
                                {
                                    SendDriverExceptionMessage($"GetDatafromUuid - Unknown function code: {fctcode.ToString()}");
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    SendDriverExceptionMessage($"GetDatafromUuid - Error with Poll set {uuid}: {e.Message}");
                }
                return modbusDataPointList;
            });
            return getDataTask.Result;
        }
    }

    /// <summary>
    /// Start all polls - driver must be started
    /// </summary>
    /// <returns>bool</returns>
    public bool PausePolling()
    {
        bool returncode = false;

        lock (lockObjPollActivation)
        {
            if (null != _modbusPoll)
            {
                _modbusPoll.PauseModbusPoll();
                returncode = true;
            }
        }

        return returncode;
    }

    /// <summary>
    /// Start all polls - driver must be started
    /// </summary>
    /// <returns>bool</returns>
    public bool StartPolling()
    {
        bool returncode = false;

        lock (lockObjPollActivation)
        {
            if (null != _modbusPoll)
            {
                _modbusPoll.ResumeModbusPoll();
                returncode = true;
            }
        }

        return returncode;
    }

    /// <summary>
    /// Stop all polls - driver must be restarted after
    /// </summary>
    /// <returns>bool</returns>
    public bool StopPolling()
    {
        bool returncode = false;

        lock (lockObjPollActivation)
        {
            if (null != _modbusPoll)
            {
                _modbusPoll.StopModbusPoll();
                returncode = true;
            }
        }

        return returncode;
    }

    /// <summary>
    /// clear internal data structure - side effect is to stop polling and disconnect from Modbus Server
    /// </summary>
    /// <returns>bool</returns>
    public bool ClearConfig()
    {
        bool returncode = false;

        if (null != _modbusSession)
        {
            StopPolling();
            _modbusSession.ClearConfiguration();
            returncode = true;
        }

        return returncode;
    }

    /// <summary>
    /// Return a boolean if at least one poll set is running
    /// </summary>
    /// <returns>bool</returns>
    public bool IsRunning()
    {
        if ((null != _modbusPoll) && (_modbusPoll.GetPollState() == PollerState.Running))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// sets modbus respond timeout msec
    /// </summary>
    /// <param name="respondtimeout">respondtimeout.</param>
    public void SetRespondTimeout(uint respondtimeout)
    {
        if (0 != respondtimeout)
        {
            _modbusDefaultConfiguration.RespondTimeout = respondtimeout;
        }
        else
        {
            _modbusDefaultConfiguration.RespondTimeout = 1000;
        }
    }

    /// <summary>
    /// sets modbus retry
    /// </summary>
    /// <param name="retries">retries.</param>
    public void SetRetries(uint retries)
    {
        if (0 != retries)
        {
            _modbusDefaultConfiguration.Retries = retries;
        }
        else
        {
            _modbusDefaultConfiguration.Retries = 3;
        }
    }

    /// <summary>
    /// sets wait waitToretry seconds
    /// </summary>
    /// <param name="waitToretrymilliseconds">waitToretry seconds.</param>
    public void SetWaitToRetryMilliseconds(uint waitToretrymilliseconds)
    {
        if (waitToretrymilliseconds >= 250)
        {
            _modbusDefaultConfiguration.WaitToRetryMilliseconds = waitToretrymilliseconds;
        }
        else
        {
            _modbusDefaultConfiguration.WaitToRetryMilliseconds = 250;
        }
    }

    /// <summary>
    /// sets poll Frenquency sec
    /// </summary>
    /// <param name="pollfrequency">pollfrequency.</param>
    public void SetPollFrequency(uint pollfrequency)
    {
        if (0 != pollfrequency)
        {
            _modbusDefaultConfiguration.PollFrequency = pollfrequency;
        }
        else
        {
            _modbusDefaultConfiguration.PollFrequency = 1000;
        }
    }

    public void SetRetryOnOldResponseThreshold(uint retries)
    {
        _modbusDefaultConfiguration.RetryOnOldResponseThreshold = retries;
    }

    /// <summary>
    /// sets Phase msec
    /// </summary>
    /// <param name="phase">phase.</param>
    public void SetPhase(uint phase)
    {
        if (0 != phase)
        {
            _modbusDefaultConfiguration.Phase = phase;
        }
        else
        {
            _modbusDefaultConfiguration.Phase = 100;
        }
    }

    /// <summary>
    /// Return Default modbus configuration
    /// </summary>
    /// <returns>ModbusConfig</returns>
    public ModbusConfig GetmodbusDefaultConfiguration()
    {
        return _modbusDefaultConfiguration;
    }

    private void InvokeInThreadPool<T>(EventHandler<T> methodToInvoke, T data)
    {
        Task.Run(() =>
        {
            try
            {
                methodToInvoke.Invoke(this, data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        });
    }

    /// <summary>
    /// Get data point from Input register buffer
    /// </summary>
    /// <param name="uuid">unique identifer</param>
    /// <param name="element">channel</param>
    /// <param name="modbusDataPoint">MOdbus data point</param>
    /// <returns>bool</returns>
    private bool GetInputRegisterDataPoint(string uuid, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        if (element.Uuid != uuid)
        {
            SendDriverExceptionMessage("GetInputRegisterDataPoint - bad uuid");
            return false;
        }

        switch (element.Modbusdatatype)
        {
            case ModbusDataType.Int16:
                return InputRegisterHelper.GetInt16DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Int16SB:
                return InputRegisterHelper.GetInt16SBDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt16:
                return InputRegisterHelper.GetUInt16DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt16SB:
                return InputRegisterHelper.GetUInt16SBDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Int32:
                return InputRegisterHelper.GetInt32DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Int32SW:
                return InputRegisterHelper.GetInt32SWDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Int32SB:
                return InputRegisterHelper.GetInt32SBDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt32:
                return InputRegisterHelper.GetUInt32DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt32SW:
                return InputRegisterHelper.GetUInt32SWDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt32SB:
                return InputRegisterHelper.GetUInt32SBDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Int64:
                return InputRegisterHelper.GetInt64DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.UInt64:
                return InputRegisterHelper.GetUInt64DataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Float:
                return InputRegisterHelper.GetFloatDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.FloatSW:
                return InputRegisterHelper.GetFloatSWDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.FloatSB:
                return InputRegisterHelper.GetFloatSBDataPoint(_modbusSession, element, ref modbusDataPoint);

            case ModbusDataType.Double:
                return InputRegisterHelper.GetDoubleDataPoint(_modbusSession, element, ref modbusDataPoint);

            default:
                SendDriverExceptionMessage("GetInputRegisterDataPoint - Unknown data type");
                return false;
        }
    }

    /// <summary>
    /// Get data point from Input register buffer
    /// </summary>
    /// <param name="uuid">unique identifer</param>
    /// <param name="element">channel</param>
    /// <param name="modbusDataPoint">MOdbus data point</param>
    /// <returns>bool</returns>
    private bool GetHoldingRegisterDataPoint(string uuid, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        if (element.Uuid != uuid)
        {
            SendDriverExceptionMessage("GetHoldingRegisterDataPoint - bad uuid");
            return false;
        }

        switch (element.Modbusdatatype)
        {
            case ModbusDataType.Int16:
                return HoldingRegisterHelper.GetInt16DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Int16SB:
                return HoldingRegisterHelper.GetInt16SBDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt16:
                return HoldingRegisterHelper.GetUInt16DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt16SB:
                return HoldingRegisterHelper.GetUInt16SBDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Int32:
                return HoldingRegisterHelper.GetInt32DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Int32SW:
                return HoldingRegisterHelper.GetInt32SWDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Int32SB:
                return HoldingRegisterHelper.GetInt32SBDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt32:
                return HoldingRegisterHelper.GetUInt32DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt32SW:
                return HoldingRegisterHelper.GetUInt32SWDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt32SB:
                return HoldingRegisterHelper.GetUInt32SBDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Int64:
                return HoldingRegisterHelper.GetInt64DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.UInt64:
                return HoldingRegisterHelper.GetUInt64DataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Float:
                return HoldingRegisterHelper.GetFloatDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.FloatSW:
                return HoldingRegisterHelper.GetFloatSWDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.FloatSB:
                return HoldingRegisterHelper.GetFloatSBDataPoint(_modbusSession, element, ref modbusDataPoint);
            case ModbusDataType.Double:
                return HoldingRegisterHelper.GetDoubleDataPoint(_modbusSession, element, ref modbusDataPoint);
            default:
                SendDriverExceptionMessage("GetHoldingRegisterDataPoint - Unknown data type");
                return false;
        }
    }

    /// <summary>
    /// Where driver exception message is generated it is also logged to Nlog
    /// </summary>
    /// <param name="reason">reason for driver exception</param>
    private void SendDriverExceptionMessage(string reason)
    {
        string propertyName = $"{_driverClientName}.DriverException";
        MessageDriverException messageException = new MessageDriverException()
        {
            PropertyName = propertyName,
            Reason = reason,
            UtcNow = DateTime.UtcNow
        };
        _modbusServer.PublishEvent<ChannelDriverException, MessageDriverException>(new ChannelDriverException(), messageException);
        Debug.WriteLine($"[DRV] {propertyName} - {reason}");
    }

    private void CreateSession(string xmlConfigFile)
    {
        try
        {
            _modbusSession = null;
            var config = ModbusConfigFactory.CreateModbusConfig(xmlConfigFile, _driverClientName, _logger);
            _modbusSession = new ModbusSession(config, _driverClientName, _logger);
        }
        catch (Exception e)
        {
            SendDriverExceptionMessage($"CreateSession - Fail to create session {e.Message}");
        }
    }

    #region IDisposable
    ~ModbusDriver()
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
        if (!_disposed)
        {
            if (disposing)
            {
                if (null != _modbusPoll)
                {
                    _modbusPoll.Dispose();
                }

                if (null != _modbusSession)
                {
                    _modbusSession.Dispose();
                }
            }

            _modbusPoll = null;
            _modbusDefaultConfiguration = null;
            _modbusSession = null;
            _disposed = true;
        }
    }
    #endregion
}
