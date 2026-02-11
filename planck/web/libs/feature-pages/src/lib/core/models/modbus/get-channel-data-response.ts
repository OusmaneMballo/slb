import { ModbusChannelData } from "./channel-data";

export interface GetChannelDataResponse {
  deviceID: string;
  channelData: ModbusChannelData[];
}
