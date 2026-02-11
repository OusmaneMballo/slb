using Newtonsoft.Json;
using DeviceRepository = Modbus.Repository.Domains.Device;
using DeviceStateRepository = Modbus.Repository.Domains.DeviceState;
using DeviceConfigurationRepository = Modbus.Repository.Domains.DeviceConfiguration;

namespace Slb.Planck.Modbus.Logic.ConversionHandler;

internal static class Convert
{
    public static DeviceConfigurationRepository ToModel(DeviceConfiguration deviceConfiguration)
    {
        return new DeviceConfigurationRepository(deviceConfiguration.Id, deviceConfiguration.UserName, deviceConfiguration.Title, deviceConfiguration.Configuration);
    }

    public static DeviceRepository ToModel(Device device)
    {
        return new DeviceRepository(device.Id, device.Name, device.IpAddress, device.PortNumber, ToModel(device.State), JsonConvert.SerializeObject(device.Configuration));
    }

    public static DeviceStateRepository ToModel(DeviceState messageState)
    {
        if (messageState == DeviceState.Draft) return DeviceStateRepository.Draft;
        if (messageState == DeviceState.Ready) return DeviceStateRepository.Ready;
        if (messageState == DeviceState.Running) return DeviceStateRepository.Running;
        if (messageState == DeviceState.Error) return DeviceStateRepository.Error;

        return DeviceStateRepository.Ready;
    }

    public static DeviceConfiguration ToDto(DeviceConfigurationRepository configurationRepository)
    {
        return new DeviceConfiguration(configurationRepository.Id, configurationRepository.UserName, configurationRepository.Title, configurationRepository.Configuration, configurationRepository.CreatedAt);
    }

    public static Device ToDto(DeviceRepository device)
    {
        ModbusConfig config = JsonConvert.DeserializeObject<ModbusConfig>(device.Configuration);
        return new Device(device.Id, device.Name, device.IpAddress, device.PortNumber, ToDto(device.state), config);
    }

    public static DeviceState ToDto(DeviceStateRepository repositoryState)
    {
        if (repositoryState == DeviceStateRepository.Draft) return DeviceState.Draft;
        if (repositoryState == DeviceStateRepository.Ready) return DeviceState.Ready;
        if (repositoryState == DeviceStateRepository.Running) return DeviceState.Running;
        if (repositoryState == DeviceStateRepository.Error) return DeviceState.Error;

        return DeviceState.Draft;
    }
}
