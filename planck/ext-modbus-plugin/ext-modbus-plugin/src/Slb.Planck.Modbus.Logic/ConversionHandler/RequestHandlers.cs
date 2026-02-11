using DeviceRepository = Modbus.Repository.Domains.Device;
using DeviceStateRepository = Modbus.Repository.Domains.DeviceState;
using DeviceConfigurationRepository = Modbus.Repository.Domains.DeviceConfiguration;

namespace Slb.Planck.Modbus.Logic.ConversionHandler;

internal static class RequestHandlers
{
    public static Device Handle(DeviceRepository device)
    {
        return Convert.ToDto(device);
    }

    public static DeviceRepository Handle(Device device)
    {
        return Convert.ToModel(device);
    }

    public static List<Device> Handle(IEnumerable<DeviceRepository> devicesRepository)
    {
        List<Device> devices = new List<Device>();

        foreach (var device in devicesRepository)
        {
            devices.Add(Convert.ToDto(device));
        }

        return devices;
    }

    public static List<DeviceConfiguration> Handle(IEnumerable<DeviceConfigurationRepository> deviceConfigurationsRepository)
    {
        List<DeviceConfiguration> deviceConfigurations = new List<DeviceConfiguration>();

        foreach (var deviceConfig in deviceConfigurationsRepository)
        {
            deviceConfigurations.Add(Convert.ToDto(deviceConfig));
        }

        return deviceConfigurations;
    }

    public static DeviceState Handle(DeviceStateRepository state) { return Convert.ToDto(state); }

    public static DeviceStateRepository Handle(DeviceState state) { return Convert.ToModel(state); }

    public static DeviceConfigurationRepository Handle(DeviceConfiguration deviceConfiguration)
    {
        return Convert.ToModel(deviceConfiguration);
    }

    public static DeviceConfiguration Handle(DeviceConfigurationRepository deviceConfigurationRepository)
    {
        return Convert.ToDto(deviceConfigurationRepository);
    }
}
