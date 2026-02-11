using System;
using System.Linq;

using Slb.Planck.Modbus.Logic.DataPublish.Handlers;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class RawDataHandlerTests
{
    [Fact]
    public void Creation_Empty()
    {
        var rawDataHandler = new RawDataHandler();
        Assert.Empty(rawDataHandler.GetLatestChannelData(""));
    }

    [Fact]
    public void PushEmptyData()
    {
        var rawDataHandler = new RawDataHandler();

        rawDataHandler.SetChannelData("device-1", new List<ModbusChannelData>() { });

        Assert.Empty(rawDataHandler.GetLatestChannelData("device-1"));
    }

    [Fact]
    public void ListOneDevice()
    {
        var rawDataHandler = new RawDataHandler();

        var data_1 = new ModbusChannelData("channel-1", DateTime.UtcNow, 10, "unit-1-1");
        var data_2 = new ModbusChannelData("channel-2", DateTime.UtcNow, 20, "unit-1-2");

        rawDataHandler.SetChannelData("device-1", new List<ModbusChannelData>() { data_1, data_2 });

        var dataList = rawDataHandler.GetLatestChannelData("device-1");
        Assert.Equal(2, dataList.Count);
        Assert.NotNull((from x in dataList.OfType<ModbusChannelData>() where x == data_1 select x).FirstOrDefault());
        Assert.NotNull((from x in dataList.OfType<ModbusChannelData>() where x == data_2 select x).FirstOrDefault());

        Assert.Empty(rawDataHandler.GetLatestChannelData("foo"));
    }

    [Fact]
    public void ListTwoDevices()
    {
        var rawDataHandler = new RawDataHandler();

        //build list 1 (2 items)
        var data_1_1 = new ModbusChannelData("channel-1-1", DateTime.UtcNow, 10, "unit-1-1");
        var data_1_2 = new ModbusChannelData("channel-1-2", DateTime.UtcNow, 20, "unit-1-2");
        rawDataHandler.SetChannelData("device-1", new List<ModbusChannelData>() { data_1_1, data_1_2 });

        //build list 2 (3 items)
        var data_2_1 = new ModbusChannelData("channel-2-1", DateTime.UtcNow, 100, "unit-2-1");
        var data_2_2 = new ModbusChannelData("channel-2-2", DateTime.UtcNow, 200, "unit-2-2");
        var data_2_3 = new ModbusChannelData("channel-2-3", DateTime.UtcNow, 300, "unit-2-3");
        rawDataHandler.SetChannelData("device-2", new List<ModbusChannelData>() { data_2_1, data_2_2, data_2_3 });

        var dataList1 = rawDataHandler.GetLatestChannelData("device-1");
        Assert.Equal(2, dataList1.Count);
        Assert.NotNull((from x in dataList1.OfType<ModbusChannelData>() where x == data_1_1 select x).FirstOrDefault());
        Assert.NotNull((from x in dataList1.OfType<ModbusChannelData>() where x == data_1_2 select x).FirstOrDefault());
        Assert.Null((from x in dataList1.OfType<ModbusChannelData>() where x == data_2_1 select x).FirstOrDefault());

        var dataList2 = rawDataHandler.GetLatestChannelData("device-2");
        Assert.Equal(3, dataList2.Count);
        Assert.NotNull((from x in dataList2.OfType<ModbusChannelData>() where x == data_2_1 select x).FirstOrDefault());
        Assert.NotNull((from x in dataList2.OfType<ModbusChannelData>() where x == data_2_2 select x).FirstOrDefault());
        Assert.NotNull((from x in dataList2.OfType<ModbusChannelData>() where x == data_2_3 select x).FirstOrDefault());
    }   
}
