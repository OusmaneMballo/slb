import { createSelector, Selector } from "@ngrx/store";

import { ModbusAcquisitionState } from "./models/modbus-acquisition-state.model";
import { ModbusBackendModel } from "../../models";

export const getDevicesSelector: Selector<
  ModbusAcquisitionState,
  Array<ModbusBackendModel.Device>
> = ({ devices }) => devices;

export const getDevicesProcessingSelector: Selector<
  ModbusAcquisitionState,
  boolean
> = ({ processing }) => processing;

export const selectDeviceSelector: Selector<
  ModbusAcquisitionState,
  ModbusBackendModel.Device
> = ({ selectedDevice }) => selectedDevice;

export const getChannelDataSelector: Selector<
  ModbusAcquisitionState,
  { [deviceID: string]: ModbusBackendModel.ModbusChannelData[] }
> = ({ channelsData }) => channelsData;

export const getDeviceChannelDataSelector = createSelector(
  getChannelDataSelector,
  selectDeviceSelector,
  (data, device) => {
    const list = data[device.id];
    if (list) {
      return [...list].sort((a, b) => {
        if (a.channelName < b.channelName) {
          return -1;
        }

        if (a.channelName > b.channelName) {
          return 1;
        }

        return 0;
      });
    }

    return [];
  },
);

export const isStartingSelector: Selector<ModbusAcquisitionState, boolean> = ({
  isStarting,
}) => isStarting;

export const isStoppingSelector: Selector<ModbusAcquisitionState, boolean> = ({
  isStopping,
}) => isStopping;

export const selectedEquipmentSelector: Selector<
  ModbusAcquisitionState,
  ModbusBackendModel.ModbusEquipment
> = ({ selectedEquipment }) => selectedEquipment;

export const getBusyChannelsSelector: Selector<
  ModbusAcquisitionState,
  ModbusBackendModel.BusyChannels[]
> = (state) => {
  const selectedDeviceChannels: ModbusBackendModel.BusyChannels = {
    deviceName: state.selectedDevice?.name,
    channels: state.selectedDevice?.configuration?.equipments
      ?.map((e) => e.channels?.map((c) => c.channelName))
      .flat(2)
      .filter((channelName) => channelName !== undefined),
  };
  const busyChannels: ModbusBackendModel.BusyChannels[] = state.devices
    .filter((d) => d.id !== state.selectedDevice?.id)
    .map((d) => ({
      deviceName: d.name,
      channels: d.configuration?.equipments
        ?.map((e) => e.channels?.map((c) => c.channelName))
        .flat(2)
        .filter((channelName) => channelName !== undefined),
    }));

  return [...busyChannels, selectedDeviceChannels].filter(
    (x) => x.channels?.length > 0,
  );
};
