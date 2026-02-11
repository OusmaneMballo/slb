using System.Collections.Generic;

namespace Slb.Planck.Modbus.Messages.Objects
{
    /// <summary>
    /// Represents a device in the Modbus system.
    /// </summary>
    public class Device
    {
        /// <summary>
        /// the uuid of the device
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// the Name of the device
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// the TCP/IP address it is connected to
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// the TCP/IP port associated with the IP address
        /// </summary>
        public int PortNumber { get; set; }

        /// <summary>
        /// the current state of the device
        /// </summary>
        public DeviceState State { get; set; }

        /// <summary>
        /// the current state of the device
        /// </summary>
        public ModbusConfig Configuration { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Device() { }

        /// <summary>
        /// Creation constructor
        /// </summary>
        public Device(string id, string name, string ipAddress, int portNumber, DeviceState state)
        {
            Id = id;
            Name = name;
            IpAddress = ipAddress;
            PortNumber = portNumber;
            State = state;
            Configuration = new ModbusConfig
            {
                Equipments = new List<ModbusEquipment>()
            };
        }

        /// <summary>
        /// Creation constructor with a configuration
        /// </summary>
        public Device(string id, string name, string ipAddress, int portNumber, DeviceState state, ModbusConfig configuration)
        {
            Id = id;
            Name = name;
            IpAddress = ipAddress;
            PortNumber = portNumber;
            State = state;
            Configuration = configuration;
        }
    }
}