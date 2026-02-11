import { DeviceState } from "./device-state";
import { ModbusConfig } from "./modbus-config";

export interface Device {
  name: string;
  id: string;
  ipAddress: string;
  portNumber: number;
  state: DeviceState;
  configuration: ModbusConfig;
}
