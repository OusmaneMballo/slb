//-----------------------------------------------------------------------
// <copyright file="Pollerpool.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

using NModbus;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.IModbusPackage;

namespace Slb.Planck.Modbus.ModbusDriver
{
    /// <summary>
    /// Enumeration on poll state pool
    /// </summary>
    public enum PollerState
    {
        Unstarted = 0,
        Running = 1,
        StopRequested = 2,
        Stopped = 3,
        PauseRequested = 4,
        Paused = 5,
    }

    /// <summary>
    /// Pool Poller - the class which start and stop polling
    /// </summary>
    public class ModbusPoll : IDisposable
    {
        private readonly object locker = new object();

        private readonly ModbusServerMessage _modbusServer;
        private readonly ILogger _logger;
        private readonly bool _logDriver;
        private readonly TaskFactory _taskFactory;
        private readonly ModbusDriver _modbusDriver;
        private readonly List<Task> _pollSetPool = new List<Task>();

        private PollerState _pollerState;

        private CancellationTokenSource tokenCancel = null;
        private CancellationToken cancel;
        private ModbusConfig _modbusConfiguration;
        private IModbusMaster _modbusMaster = null;
        private ModbusSession _modbusSession;
        private bool disposed = false; // to detect redundant calls
        private TcpClient tcpclient = null;

        /// <summary>
        /// The method which fires the Data Event
        /// </summary>
        /// <param name="modbusDriver">Modbus driver</param>
        public ModbusPoll(ModbusDriver modbusDriver, ILogger logger, bool logDriver)
        {
            if (modbusDriver == null) throw new ArgumentNullException(nameof(modbusDriver));

            _modbusDriver = modbusDriver;
            _logger = logger;
            _logDriver = logDriver;

            // Create server
            _modbusServer = new ModbusServerMessage("Poll Server");

            // Define task Factory
            var taskScheduler = new ModbusPolltask();
            _taskFactory = new TaskFactory(taskScheduler);

            _pollerState = PollerState.Stopped;
        }

        /// <summary>
        /// The method which fires the Data Event
        /// </summary>
        /// <param name="session">Modbus session</param>
        public void InitializePoller(ModbusSession session)
        {
            _modbusConfiguration = _modbusDriver.GetmodbusDefaultConfiguration();
            if (null != session)
            {
                _modbusSession = session;
                _modbusConfiguration = session.GetModbusConf();
                StopModbusPoll();
            }
            else
            {
                SendDriverErrorMessage("InitializePoller - session is null.");
            }
        }

        /// <summary>
        /// GetPollState
        /// </summary>
        /// <returns>PollerState</returns>
        public PollerState GetPollState()
        {
            return _pollerState;
        }

        /// <summary>
        /// The method that will stops all polling - need to issue a start
        /// </summary>
        public void StopModbusPoll()
        {
            if ((tokenCancel != null) &&
                !tokenCancel.IsCancellationRequested &&
                (_pollerState == PollerState.Running))
            {

                try
                {
                    SetStopPollSet();
                    tokenCancel.Cancel();
                }
                catch (Exception e)
                {
                    SendDriverErrorMessage($"ModbusPoll StopPoll Failed: {e.Message}");
                }

            }
        }

        /// <summary>
        /// Pause pollset
        /// </summary>
        public void PauseModbusPoll()
        {
            if (null != _modbusConfiguration)
            {
                for (int i = 0; i < _modbusConfiguration.PollSetConfig.Count; i++)
                {
                    _modbusConfiguration.PollSetConfig[i].PausePollSet();
                }

                _pollerState = PollerState.Paused;
            }
        }

        /// <summary>
        /// Resume pool set
        /// </summary>
        public void ResumeModbusPoll()
        {
            for (int i = 0; i < _modbusConfiguration.PollSetConfig.Count; i++)
            {
                _modbusConfiguration.PollSetConfig[i].ResumePollSet();
            }

            _pollerState = PollerState.Running;
        }

        /// <summary>
        /// The method which starts polling Modbus driver
        /// </summary>
        public void StartModbusPoll()
        {
            if (null != _modbusConfiguration && null != _modbusConfiguration.PollSetConfig)
            {
                tokenCancel = new CancellationTokenSource();
                cancel = tokenCancel.Token;

                for (int i = 0; i < _modbusConfiguration.PollSetConfig.Count; i++)
                {
                    if (_modbusConfiguration.PollSetConfig[i].PollValidated)
                    {
                        int delay = _modbusConfiguration.PollSetConfig[i].Phase;
                        if (delay > 0.0)
                        {
                            var timetowait = Task.Run(async delegate
                            {
                                await Task.Delay(delay);
                            });
                            timetowait.Wait();
                        }

                        _modbusConfiguration.PollSetConfig[i].PollState = PollerState.Running;

                        PollSet pollset = _modbusConfiguration.PollSetConfig[i];

                        string tcpipAddress = _modbusConfiguration.IpAddress;
                        int tcpipPort = _modbusConfiguration.TcpIpPort;

                        var onePoll = _taskFactory.StartNew(
                            _ => ReadRegisterTask(tcpipAddress, tcpipPort, pollset),
                            tokenCancel.Token,
                            TaskCreationOptions.LongRunning);

                        _pollSetPool.Add(onePoll);
                        SendDriverInfoMessage($"PollSet with id: `{pollset.UuidStr}` has been added with a rate of {pollset.PollRate}.");
                    }
                }

                _pollerState = PollerState.Running;

                // Wait here for end of polls - free ressources when finished
                WaitforAllPolls();
            }
            else
            {
                SendDriverErrorMessage("Undefined session - no session and configuration defined");
            }
        }

        private void ReadRegisterTask(string tcpipAddress, int tcpipPort, PollSet pollSet)
        {
            SendDriverInfoMessage("ReadRegisterTask Started");
            while (!cancel.IsCancellationRequested && !cancel.WaitHandle.WaitOne(pollSet.PollRate))
            {
                try
                {
                    if (cancel.IsCancellationRequested)
                    {
                        SendDriverErrorMessage($"ReadRegisterTask: IsCancellationRequested");
                        break;
                    }

                    if (_pollerState == PollerState.Running)
                    {
                        ReadModbusRegisters(tcpipAddress, tcpipPort, pollSet);
                    }
                }
                catch (Exception ex)
                {
                    SendDriverErrorMessage($"ReadRegisterTask Error: {ex.Message}");
                }
            }
            SendDriverInfoMessage("ReadRegisterTask Ended");
        }

        /// <summary>
        ///   Call back for check and reconnect
        /// </summary>
        /// <param name = "pollset">pollset</param>
        /// <param name = "tcpipPort">tcp ip port</param>
        /// <param name = "tcpipAddress">ip address</param>
        /// <returns>bool</returns> 
        public bool CheckConnectReconnect(PollSet pollset, int tcpipPort, string tcpipAddress)
        {
            bool cliConnected = false;

            lock (locker)
            {
                if (tcpclient == null || !tcpclient.Connected)
                {
                    try
                    {
                        pollset.IncrementTcpDisconnectionCounter();

                        if (tcpclient != null)
                        {
                            tcpclient.Close();
                        }

                        tcpclient = null;
                        tcpclient = new TcpClient(tcpipAddress, tcpipPort);

                        if (tcpclient.Connected)
                        {
                            if (null == _modbusMaster)
                            {
                                _modbusMaster = ModbusDriverFactory.CreateModbusMasterIp(tcpclient, _modbusConfiguration, _logger, _logDriver);
                            }
                            else
                            {
                                _modbusMaster.Dispose();
                                _modbusMaster = null;
                                if (null != tcpclient)
                                {
                                    _modbusMaster = ModbusDriverFactory.CreateModbusMasterIp(tcpclient, _modbusConfiguration, _logger, _logDriver);
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        SendDriverInfoMessage($"CheckConnectReconnect: {e.Message}");
                        Thread.Sleep((int)_modbusConfiguration.WaitToRetryMilliseconds);
                    }
                }

                if (tcpclient != null)
                {
                    cliConnected = tcpclient.Connected;
                }
                else
                {
                    if (null != _modbusMaster)
                    {
                        _modbusMaster.Dispose();
                        _modbusMaster = null;
                        cliConnected = false;
                    }
                }
            }

            return cliConnected;
        }

        /// <summary>
        ///  Call back for read Modbus code 1,4,5
        /// </summary>
        /// <param name = "pollset">pollset</param>
        /// <param name = "tcpipPort">tcp ip port</param>
        /// <param name = "tcpipAddress">ip address</param>
        public void ReadModbusRegisters(string tcpipAddress, int tcpipPort, PollSet pollset)
        {
            try
            {
                if (null == tcpclient)
                {
                    SendDriverInfoMessage("ReadModbusRegisters - null tcp client.");
                }

                bool cliConnected = CheckConnectReconnect(pollset, tcpipPort, tcpipAddress);
                if (cliConnected && (null != _modbusSession) && (null != _modbusMaster))
                {
                    try
                    {
                        byte slaveId = pollset.SlaveId;
                        ushort fctCode = pollset.ModbusFunctionCode;
                        ushort startAddress = pollset.StartAddress;
                        ushort numInputs = pollset.Length;
                        ushort[] inputs = null;

                        if (fctCode == 1)
                        {
                            // read coils
                            pollset.IncrementTransmitCounter();

                            bool[] boolInputs = _modbusMaster.ReadCoils(slaveId, startAddress, numInputs);

                            pollset.IncrementReceivedCounter();
                            long millis = CurrentmilliSecond.Millis;
                            inputs = Array.ConvertAll<bool, ushort>(boolInputs, Convert.ToUInt16);
                            bool overwrtie = _modbusSession.GetcoilRegisterBuffer().SetRegisterValue(millis, startAddress, numInputs, inputs);
                            if (overwrtie)
                            {
                                pollset.IncrementPollSetOverWrttenCounter();
                            }
                        }
                        else if (fctCode == 2)
                        {
                            // read coils
                            pollset.IncrementTransmitCounter();

                            bool[] boolInputs = _modbusMaster.ReadInputs(slaveId, startAddress, numInputs);

                            pollset.IncrementReceivedCounter();
                            long millis = CurrentmilliSecond.Millis;
                            inputs = Array.ConvertAll<bool, ushort>(boolInputs, Convert.ToUInt16);
                            bool overwrtie = _modbusSession.GetdiscreteinputRegisterBuffer().SetRegisterValue(millis, startAddress, numInputs, inputs);
                            if (overwrtie)
                            {
                                pollset.IncrementPollSetOverWrttenCounter();
                            }

                        }
                        else if (fctCode == 4)
                        {
                            // read input register
                            pollset.IncrementTransmitCounter();

                            inputs = _modbusMaster.ReadInputRegisters(slaveId, startAddress, numInputs);

                            pollset.IncrementReceivedCounter();
                            long millis = CurrentmilliSecond.Millis;
                            bool overwrtie = _modbusSession.GetinputRegisterBuffer().SetRegisterValue(millis, startAddress, numInputs, inputs);
                            if (overwrtie)
                            {
                                pollset.IncrementPollSetOverWrttenCounter();
                            }
                        }
                        else if (fctCode == 3)
                        {
                            // read holding register
                            pollset.IncrementTransmitCounter();

                            inputs = _modbusMaster.ReadHoldingRegisters(slaveId, startAddress, numInputs);

                            pollset.IncrementReceivedCounter();
                            long millis = CurrentmilliSecond.Millis;
                            bool overwrite = _modbusSession.GetholdingRegisterBuffer().SetRegisterValue(millis, startAddress, numInputs, inputs);
                            if (overwrite)
                            {
                                pollset.IncrementPollSetOverWrttenCounter();
                            }

                        }

                        MessageModbusData messageData = new MessageModbusData()
                        {
                            PropertyName = ReturnPropertyName("ModbusDataPolled"),
                            UtcNow = DateTime.UtcNow,
                            PollIdentifier = pollset.UuidStr,
                            FunctionCode = fctCode
                        };

                        _modbusServer.PublishEvent<ChannelData, MessageModbusData>(new ChannelData(), messageData);
                    }
                    catch (Exception e)
                    {
                        if (e is FormatException || e is NotImplementedException || e is TimeoutException || e is IOException || e is InvalidOperationException)
                        {
                            pollset.IncrementModbusExceptionCounter();

                            SendModbusErrorMessage($"{e.Message}");
                            Thread.Sleep((int)_modbusConfiguration.WaitToRetryMilliseconds);
                        }
                    }
                }
                else
                {
                    SendDriverInfoMessage($"ReadModbusRegisters ERROR: no more connected");
                }
            }
            catch (Exception e)
            {
                SendDriverErrorMessage($"ReadModbusRegisters ERROR: {e.Message}");
            }
        }

        /// <summary>
        /// Resume pool set
        /// </summary>
        private void SetStopPollSet()
        {
            for (int i = 0; i < _modbusConfiguration.PollSetConfig.Count; i++)
            {
                _modbusConfiguration.PollSetConfig[i].StopPollSet();
            }
        }

        /// <summary>
        ///   Wait for all polls and dispose object - this correspond to a stop acquistion
        /// </summary>
        private void WaitforAllPolls()
        {
            try
            {
                Task.WaitAll(_pollSetPool.ToArray());
            }
            catch (AggregateException e)
            {
                int pollsetNumber = 0;
                foreach (var exception in e.InnerExceptions)
                {
                    string message = $"Poll set number: {pollsetNumber} ";
                    if (exception is TaskCanceledException canceledException)
                    {
                        message += $"TaskCanceledException: poll set number: {canceledException.Task?.Id}";
                        SendDriverErrorMessage(message);
                    }
                    else
                    {
                        message += $"Exception:  {exception.GetType().Name}";
                        SendDriverErrorMessage(message);
                    }

                    pollsetNumber = pollsetNumber + 1;
                }
            }
            finally
            {
                _pollerState = PollerState.Stopped;
                tokenCancel.Dispose();

                // Free socket and modbus master
                if (null != _modbusMaster)
                {
                    _modbusMaster.Dispose();
                    _modbusMaster = null;
                }

                if (null != tcpclient)
                {
                    tcpclient.Close();
                    tcpclient = null;
                }

                _pollSetPool.Clear();

                SendDriverInfoMessage("Poll set are stopped");
            }
        }

        /// <summary>
        /// Return property taged with driver name if not n ull
        /// </summary>
        /// <param name="propertyIn">reason for driver exception</param>
        /// <returns>string</returns>
        private string ReturnPropertyName(string propertyIn)
        {
            return $"{_modbusDriver.GetDriverClientName()}.{propertyIn}";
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
        /// Where driver exception message is generated it is also logged to Nlog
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
        /// Where driver Modbus exception message is generated it is also logged to Nlog
        /// </summary>
        /// <param name="reason">reason for driver exception</param>
        private void SendModbusErrorMessage(string reason)
        {
            string propertyName = ReturnPropertyName("ModbusException");
            MessageModbusException messageException = new MessageModbusException()
            {
                PropertyName = propertyName,
                Reason = reason,
                UtcNow = DateTime.UtcNow
            };

            _modbusServer.PublishEvent<ChannelModbusException, MessageModbusException>(new ChannelModbusException(), messageException);
            Debug.WriteLine($"[DRV] {propertyName} - {reason}");
        }

        #region IDisposable
        ~ModbusPoll()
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
            if (!disposed)
            {
                if (disposing)
                {
                    if (_modbusMaster != null)
                    {
                        _modbusMaster.Dispose();
                    }

                    if (tokenCancel != null)
                    {
                        tokenCancel.Dispose();
                    }

                    if (tcpclient != null)
                    {
                        tcpclient.Close();
                    }
                }

                _modbusMaster = null;
                tokenCancel = null;
                disposed = true;
            }
        }
        #endregion
    }
}
