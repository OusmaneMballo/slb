import { FunctionCode } from "./function-code";
import { ModbusChannel } from "./modbus-channel";

export interface ModbusEquipment {
  internalId: string;
  name: string;
  serverId: string;
  pollRate: string;
  functionCode: FunctionCode;
  channels: ModbusChannel[];

  // Metadata for frontend
  valid?: boolean;
}
