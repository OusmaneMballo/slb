using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusDataPointTests
{ 
    [Fact]
    public void DefaultConstructor_SetsAllPropertiesToDefaultValues()
    {
        var dataPoint = new ModbusDataPoint();

        Assert.Equal(string.Empty, dataPoint.Uuid);
        Assert.Equal(string.Empty, dataPoint.ChannelName);
        Assert.Equal(string.Empty, dataPoint.ModbusDataTypeStr);
        Assert.Equal(string.Empty, dataPoint.AcquisitionUnit);
        Assert.Equal(string.Empty, dataPoint.MeasurementType);
        Assert.Null(dataPoint.ReadDataValue);
        Assert.Null(dataPoint.WriteDataValue);
        Assert.Null(dataPoint.WriteArrayDataValue);
    }

    [Fact]
    public void ConstructorWithChannel_SetsPropertiesFromChannel()
    {
        var channel = new Channel("testUuid", "driver-name");
        channel.ChannelName = "testChannelName";
        channel.ModbusDataTypeStr = "testType";
        channel.AcquisitionUnit = "testUnit";
        channel.MeasurementType = "testMeasurement";
        
        var dataPoint = new ModbusDataPoint(channel);

        Assert.Equal(channel.Uuid, dataPoint.Uuid);
        Assert.Equal(channel.ChannelName, dataPoint.ChannelName);
        Assert.Equal(channel.ModbusDataTypeStr, dataPoint.ModbusDataTypeStr);
        Assert.Equal(channel.AcquisitionUnit, dataPoint.AcquisitionUnit);
        Assert.Equal(channel.MeasurementType, dataPoint.MeasurementType);
    }

    [Fact]
    public void InternalCopy_CopiesPropertiesFromOtherDataPoint()
    {
        var original = new ModbusDataPoint
        {
            Uuid = "testUuid",
            ChannelName = "testName",
            ModbusDataTypeStr = "testType",
            AcquisitionUnit = "testUnit",
            MeasurementType = "testMeasurement",
            MilliSinceEpoch = 123456789,
            ReadDataValue = "testReadValue",
            WriteDataValue = "testWriteValue"
        };

        var copy = new ModbusDataPoint();
        copy.InternalCopy(original);

        Assert.Equal(original.Uuid, copy.Uuid);
        Assert.Equal(original.ChannelName, copy.ChannelName);
        Assert.Equal(original.ModbusDataTypeStr, copy.ModbusDataTypeStr);
        Assert.Equal(original.AcquisitionUnit, copy.AcquisitionUnit);
        Assert.Equal(original.MeasurementType, copy.MeasurementType);
        Assert.Equal(original.MilliSinceEpoch, copy.MilliSinceEpoch);
        Assert.Equal(original.ReadDataValue, copy.ReadDataValue);
        Assert.Equal(original.WriteDataValue, copy.WriteDataValue);
    }
}
