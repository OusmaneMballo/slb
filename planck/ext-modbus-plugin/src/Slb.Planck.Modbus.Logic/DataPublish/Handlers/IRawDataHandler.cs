namespace Slb.Planck.Modbus.Logic.DataPublish.Handlers;

public interface IRawDataHandler
{
	void SetChannelData(string deviceID, IList<ModbusChannelData> dataList);
	ICollection<ModbusChannelData> GetLatestChannelData(string deviceID);
}
