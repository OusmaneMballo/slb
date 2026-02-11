using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.DataPublish;

public interface ITimeDataPublisher
{
	/// <summary>
	/// start a publishing session
	/// </summary>
	/// <param name="channels"></param>
	/// <param name="token"></param>
	/// <returns>the dictionary of writer sessions</returns>
	Task<Dictionary<string,string>> Start(IEnumerable<Channel> channels, string producerName, CancellationToken token);

	Task PublishData(string deviceID, Dictionary<string, string> sessions, IList<ModbusChannelData> dataList, bool toTimeDataService, CancellationToken token);

    Task Stop(Dictionary<string, string> sessions, CancellationToken token);
}