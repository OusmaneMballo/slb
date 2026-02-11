import { DataType } from "./data-type";

export interface ModbusChannel {
  dataType: DataType;
  address: number;
  channelName: string;
  unit: string;

  // Metadata for frontend
  valid?: boolean;
}
