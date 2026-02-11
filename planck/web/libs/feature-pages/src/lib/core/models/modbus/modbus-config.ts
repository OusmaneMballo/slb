import { ModbusEquipment } from "./modbus-equipment";

export interface ModbusConfig {
  version: string;
  equipments: ModbusEquipment[];

  // Metadata for frontend
  valid?: boolean;
}
