using System.Collections.Generic;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class ModbusDriverHelper
{
    public static IList<PollSet> GetPollSetList(ModbusSession session)
    {
        List<PollSet> pollSets = new List<PollSet>();
        if (null != session && null != session.GetModbusConf())
        {
            pollSets.AddRange(session.GetModbusConf().PollSetConfig);
        }
        return pollSets;
    }
}
