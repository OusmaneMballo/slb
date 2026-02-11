using System.IO;
using System.Linq;
using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusDriverHelperTests
{
    [Fact]
    public void GetPollSetList()
    {
        Assert.Empty(ModbusDriverHelper.GetPollSetList(null));
    }

    //[Fact]
    //public void GetChannelList_NullSession_NotEmptyList()
    //{
    //    const string CHANNEL_NAME = "Discrete_Input_1";
    //    var content = File.ReadAllText("Data\\SimpleSample.xml");
    //    ModbusSession session = new ModbusSession(content, "MyDriver", null);
    //    Assert.True(session.SessionSettingsBuild());

    //    var list = ModbusDriverHelper.GetChannelList(session);
    //    Assert.NotEmpty(list);
    //    Assert.Equal(CHANNEL_NAME, list[0].ChannelName);

    //    var found = list.First(u => u.ChannelName == CHANNEL_NAME);
    //    Assert.Equal(CHANNEL_NAME, found.ChannelName);

    //    found = list.FirstOrDefault(u => u.ChannelName == "toto");
    //    Assert.Null(found);
    //}
}
