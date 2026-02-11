using System.Text;
using Microsoft.Extensions.Options;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.Connection
{
    public class ModbusDriverClient : IDisposable
    {
        private readonly IOptions<LogOptions> _logOptions;
        private readonly IOptions<ModbusOptions> _modbusOptions;
        private readonly ITimeDataPublisher _timeDataPublisher;
        private readonly ILogger _logger;

        private string _deviceId = string.Empty;
        private string _producerName = string.Empty;
        private ModbusDriver.ModbusDriver _modbusDriver = null;
        private Dictionary<string, string> _writerSessions = null;
        private Thread _thread = null;

        public ModbusDriverClient(ITimeDataPublisher timeDataPublisher,
            IOptions<ModbusOptions> modbusOptions,
            IOptions<LogOptions> logOptions,
            ILogger logger)
        {
            _timeDataPublisher = timeDataPublisher.ThrowIfNull<ITimeDataPublisher>(nameof(timeDataPublisher));
            _modbusOptions = modbusOptions.ThrowIfNull<IOptions<ModbusOptions>>(nameof(logOptions));
            _logOptions = logOptions.ThrowIfNull<IOptions<LogOptions>>(nameof(logOptions));
            _logger = logger.ThrowIfNull<ILogger>(nameof(logger));
        }

        public bool Init(string deviceId, string deviceName, string address, int port)
        {
            if (string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(address) || port <= 0)
            {
                _logger.LogError($"ModbusDriverClient - Invalid parameters.");
                return false;
            }
            _deviceId = deviceId;
            _producerName = deviceName;
            _modbusDriver = CreateDriver(_deviceId, address, (ushort)port);
            if (_modbusDriver == null)
            {
                _logger.LogError($"ModbusDriverClient - Client creation failed.");
                return false;
            }
            _modbusDriver.ModbusDataReceivedEvent += OnModbusDataReceived;
            _modbusDriver.ModbusExceptionReceivedEvent += OnModbusExceptionReceived;
            _modbusDriver.DriverExceptionRaisedEvent += OnDriverExceptionRaised;
            _modbusDriver.DriverInformationRaisedEvent += OnDriverInformationRaised;
            return true;
        }

        public bool UpdateConfig(string config)
        {
            try
            {
                if (!_modbusDriver.LoadConfiguration(config))
                {
                    _logger.LogInformation($"ModbusDriverClient - UpdateConfig: Bad configuration.");
                    return false;
                }
                _logger.LogInformation($"ModbusDriverClient - UpdateConfig: Configuration updated.");
                LogConfiguration(_modbusDriver.GetmodbusDefaultConfiguration());
                return true;
            }
            catch (Exception err)
            {
                _logger.LogError($"ModbusDriverClient - UpdateConfig Error: {err.Message}.");
            }
            return false;
        }

        public void Start()
        {
            _logger.LogInformation($"Start Modbus client with id= {_deviceId}.");
            if ((_thread == null) && (_modbusDriver != null))
            {
                _writerSessions = _timeDataPublisher.Start(_modbusDriver.Channels, _producerName, new()).GetAwaiter().GetResult();

                _thread = new Thread(_modbusDriver.StartPollingService);
                _thread.Start();
            }
            else
            {
                _logger.LogWarning("Modbus client already running.");
            }
        }

        public void Stop()
        {
            _logger.LogInformation($"Stop Modbus client with id= {_deviceId} ...");
            if (_modbusDriver != null)
            {
                _timeDataPublisher.Stop(_writerSessions, new()).GetAwaiter().GetResult();

                _modbusDriver.StopPolling();
            }

            _logger.LogInformation("Modbus client's polling stopped.");

            if (_thread != null)
            {
                if (!_thread.Join(10000)) // StopPolling take a lot of time
                {
                    _logger.LogWarning("Abort Modbus client thread");
                    try
                    {
                        // TODO: How to stop the thread?
                        // Abort should not be called anymore.
                        // Will raise an exception at runtime.
#pragma warning disable SYSLIB0006
                        _thread.Abort();
#pragma warning restore SYSLIB0006
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Abort Error: {ex.Message}");
                    }
                }

                _thread = null;
            }
        }

        private ModbusDriver.ModbusDriver CreateDriver(string id, string address, ushort port)
        {
            try
            {
                _logger.LogInformation($"ModbusDriverClient - Create Driver: id= {id} / {address}:{port}.");

                bool activateNModbusLog = _logOptions.Value.LogDriverInformation;

                var modbusDriver = new ModbusDriver.ModbusDriver(address, port, $"ModbusDriver-{id}", _logger, activateNModbusLog);

                modbusDriver.SetRetries(_modbusOptions.Value.Retries);
                modbusDriver.SetWaitToRetryMilliseconds(_modbusOptions.Value.WaitToRetry);
                modbusDriver.SetPollFrequency(_modbusOptions.Value.PollFrequency);
                modbusDriver.SetPhase(_modbusOptions.Value.Phase);
                modbusDriver.SetRespondTimeout(_modbusOptions.Value.RespondTimeout);
                modbusDriver.SetRetryOnOldResponseThreshold(_modbusOptions.Value.RetryOnOldResponseThreshold);

                return modbusDriver;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ModbusDriverClient - Create Modbus Driver: id= {id} / {address}:{port} - Exception: {ex.Message}");
            }
            return null;
        }

        private void OnModbusDataReceived(object sender, ModbusDataEventArgs e)
        {
            if (e.PropertyName.Contains("ModbusData") && e!.Reason!.ToString()!.Contains("DataPolled"))
            {
                var driver = sender as ModbusDriver.ModbusDriver;
                var modbusDataPointList = driver!.GetDatafromUuid((string)e.PollIdentifier);

                var dataList = new List<ModbusChannelData>();

                var nowTime = DateTime.UtcNow;
                foreach (var item in modbusDataPointList)
                {
                    if (_logOptions.Value.ShowAcquisition)
                    {
                        var msg = $"Channel: {item.ChannelName} / Measurement: {item.MeasurementType} / Unit: {item.AcquisitionUnit} / Value: {item.ReadDataValue}";
                        _logger.LogInformation(msg);
                    }

                    dataList.Add(
                        new ModbusChannelData(item.ChannelName,
                        nowTime,
                        Convert.ToDouble(item.ReadDataValue),
                        item.AcquisitionUnit));
                }
                _timeDataPublisher.PublishData(_deviceId, _writerSessions, dataList, true, new());
            }
        }

        private void OnModbusExceptionReceived(object sender, ModbusExceptionEventArgs e)
        {
            if (e.PropertyName.Contains("ModbusException"))
            {
                var driver = (ModbusDriver.ModbusDriver)sender;
                _logger.LogError($"Driver: {driver.GetDriverClientName()} - Origin: {e.PropertyName} - Message: {e.Reason}");
            }
        }

        private void OnDriverExceptionRaised(object sender, DriverExceptionEventArgs e)
        {
            if (_logOptions.Value.LogDriverException && e.PropertyName.Contains("DriverException"))
            {
                var driver = (ModbusDriver.ModbusDriver)sender;
                _logger.LogError($"Driver: {driver.GetDriverClientName()} - Origin: {e.PropertyName} - Message: {e.Reason}");
            }
        }

        private void OnDriverInformationRaised(object sender, DriverInformationEventArgs e)
        {
            if (_logOptions.Value.LogDriverInformation && e.PropertyName.Contains("DriverInformation"))
            {
                var driver = (ModbusDriver.ModbusDriver)sender;
                _logger.LogInformation($"Driver: {driver.GetDriverClientName()} - Origin: {e.PropertyName} - Message: {e.Reason}");
            }
        }

        private void LogConfiguration(ModbusDriver.ModbusConfig config)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Driver Configuration is:");
            sb.AppendLine($"Address: {config.IpAddress}:{config.TcpIpPort}");
            sb.AppendLine($"/ Phase: {config.Phase}");
            sb.AppendLine($"/ PollFrequency: {config.PollFrequency}");
            sb.AppendLine($"/ RespondTimeout: {config.RespondTimeout}");
            sb.AppendLine($"/ Retries: {config.Retries}");
            sb.AppendLine($"/ WaitToRetryMilliseconds: {config.WaitToRetryMilliseconds}");
            sb.AppendLine($"/ RetryOnOldResponseThreshold: {config.RetryOnOldResponseThreshold}");
            _logger.LogInformation(sb.ToString());
        }

        #region IDisposable implementation
        ~ModbusDriverClient()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            Stop();
            if (disposing)
            {
                if (_modbusDriver != null)
                {
                    _modbusDriver.ModbusDataReceivedEvent -= OnModbusDataReceived;
                    _modbusDriver.ModbusExceptionReceivedEvent -= OnModbusExceptionReceived;
                    _modbusDriver.DriverExceptionRaisedEvent -= OnDriverExceptionRaised;
                    _modbusDriver.DriverInformationRaisedEvent -= OnDriverInformationRaised;

                    _modbusDriver.Dispose();
                }
                _modbusDriver = null;
            }
        }
        #endregion
    }
}
