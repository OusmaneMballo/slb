import { ModbusBackendModel } from "../../../models";

export interface ModbusAcquisitionState {
  devices: ModbusBackendModel.Device[];
  selectedDevice: ModbusBackendModel.Device;
  selectedEquipment: ModbusBackendModel.ModbusEquipment;
  channelsData: { [deviceID: string]: ModbusBackendModel.ModbusChannelData[] };
  processing: boolean;
  isStarting: boolean;
  isStopping: boolean;
  errors: string[];
}
