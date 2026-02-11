using Slb.Planck.Core.TimeData.Messages.Writer.Objects;
using Slb.Planck.Core.TimeData.Messages.Writer;
using Slb.Planck.Core.TimeData.Messages.Context;
using Slb.Planck.Core.TimeData.Messages.Objects;
using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.DataPublish
{
    public static class TimeDataHelper
    {
        public static GetOrCreateWriterContextRequest CreateWriterContextRequest(string wellboreId, string producerName)
        {
            const string protocol = "Modbus";
            var contextRequest = new GetOrCreateWriterContextRequest
            {
                Producer = producerName,
                WellboreId = wellboreId,
                Metadata = new Dictionary<string, string>
                    {
                        { "Protocol", protocol }
                    }
            };
            return contextRequest;
        }

        public static StartWriterSessionsRequest CreateWriterSessionRequest(string contextId, IEnumerable<Channel> channels)
        {
            var descriptions = new List<WriterSessionDescription>();

            foreach (var channel in channels)
            {
                descriptions.Add(new WriterSessionDescription { ChannelName = channel.ChannelName, Unit = channel.AcquisitionUnit });
            }

            var request = new StartWriterSessionsRequest
            {
                ContextId = contextId,
                Descriptions = descriptions.ToArray()
            };

            return request;
        }

        public static SaveChannelDataRequest CreateSaveChannelDataRequest(Dictionary<string, string> sessions, IEnumerable<ModbusChannelData> dataList, ILogger logger)
        {
            var data = new List<ChannelData>();

            if ((sessions != null) && (null != dataList))
            {
                foreach (var item in dataList)
                {
                    if (sessions.TryGetValue(item.ChannelName, out var id))
                    {
                        data.Add(new ChannelData { WriterSessionId = id, Values = new[] { new TimeData { Time = item.Time, Value = item.Value } } });
                    }
                    else
                    {
                        logger.LogError($"No session id found for {item.ChannelName}");
                    }
                }
            }

            var request = new SaveChannelDataRequest()
            {
                ChannelData = data.ToArray()
            };

            return request;
        }
    }
}
