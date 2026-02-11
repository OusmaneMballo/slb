using System;

using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.ModbusDriver;
using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class TimeDataHelperTests
{
    [Fact]
    public void CreateWriterContextRequest()
    {
        var result = TimeDataHelper.CreateWriterContextRequest("abcd", "device1");
        Assert.Equal("abcd", result.WellboreId);
        Assert.Equal("device1", result.Producer);
        Assert.Single(result.Metadata);
        Assert.True(result.Metadata.ContainsKey("Protocol"));
        Assert.Equal("Modbus", result.Metadata["Protocol"]);
    }

    [Fact]
    public void CreateWriterSessionRequest()
    {
        var channelList = new List<Channel>()
        {
            new Channel("id1", "driver-name"){ ChannelName= "channel-1", AcquisitionUnit="unit-1"},
            new Channel("id2", "driver-name"){ ChannelName= "channel-2", AcquisitionUnit="unit-2"},
        };

        var result = TimeDataHelper.CreateWriterSessionRequest("1234", channelList);
        Assert.Equal("1234", result.ContextId);
        Assert.Equal(2, result.Descriptions.Length);
        Assert.Equal("channel-2", result.Descriptions[1].ChannelName);
        Assert.Equal("unit-2", result.Descriptions[1].Unit);
    }

    [Fact]
    public void CreateWriterSessionRequest_Emtpy()
    {
        var result = TimeDataHelper.CreateWriterSessionRequest("1234", new List<Channel>());
        Assert.Equal("1234", result.ContextId);
        Assert.Empty(result.Descriptions);
    }

    [Fact]
    public void CreateSaveChannelDataRequest_NullParams()
    {
        var result = TimeDataHelper.CreateSaveChannelDataRequest(null, null, NullLogger.Instance);
        Assert.Empty(result.ChannelData);
    }

    [Fact]
    public void CreateSaveChannelDataRequest_Empty()
    {
        var result = TimeDataHelper.CreateSaveChannelDataRequest(new Dictionary<string, string>(), new List<ModbusChannelData>(), NullLogger.Instance);
        Assert.Empty(result.ChannelData);
    }

    [Fact]
    public void CreateSaveChannelDataRequest()
    {
        var sessions = new Dictionary<string, string>()
        {
            {"channel-1", "1"},
            {"channel-2", "2"},
        };

        var dataList = new List<ModbusChannelData>()
        {
            new ModbusChannelData("channel-1", DateTime.UtcNow, 11, "unit-1"),
            new ModbusChannelData("channel-2", DateTime.UtcNow, 22, "unit-2")
        };

        var result = TimeDataHelper.CreateSaveChannelDataRequest(sessions, dataList, NullLogger.Instance);
        Assert.NotEmpty(result.ChannelData);
    }
}
