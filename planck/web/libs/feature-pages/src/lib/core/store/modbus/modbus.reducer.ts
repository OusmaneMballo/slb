import { Action, createReducer, on } from "@ngrx/store";

import { ModbusAcquisitionActions } from ".";
import { ModbusAcquisitionState } from "./models/modbus-acquisition-state.model";
import { ModbusBackendModel } from "../../models";

export const modbusStateKey = "modbusState";

export const initialState: ModbusAcquisitionState = {
  devices: [],
  selectedDevice: null,
  selectedEquipment: null,
  errors: [],
  processing: false,
  channelsData: {},
  isStarting: false,
  isStopping: false,
};

export const modbusAcquisitionReducer = createReducer(
  initialState,

  // Create Device actions
  on(ModbusAcquisitionActions.createDevice, (state, action) => ({
    ...state,
    processing: true,
  })),
  on(ModbusAcquisitionActions.createDeviceSuccess, (state, action) => {
    const devices = [...state.devices];
    if (devices.length === 0) {
      const next: ModbusAcquisitionState = {
        ...state,
        devices: [...state.devices, action.data],
        selectedDevice: action.data,
        processing: false,
      };
      return next;
    } else {
      const next: ModbusAcquisitionState = {
        ...state,
        devices: [...state.devices, action.data],
        processing: false,
      };
      return next;
    }
  }),
  on(ModbusAcquisitionActions.createDeviceFailure, (state, action) => ({
    ...state,
    processing: false,
  })),

  // Get all devices actions
  on(ModbusAcquisitionActions.getDevices, (state, action) => ({
    ...state,
    processing: true,
  })),
  on(ModbusAcquisitionActions.getDevicesSuccess, (state, action) => {
    const modbusDevices = action.data.map((device) => {
      if (device.configuration) {
        const updatedConfiguration = {
          ...device.configuration,
          valid: true,
          equipments: device.configuration.equipments.map((equipment) => ({
            ...equipment,
            valid: true,
            channels: equipment.channels.map((channel) => ({
              ...channel,
              valid: true,
            })),
          })),
        };
        return {
          ...device,
          configuration: updatedConfiguration,
        };
      }

      return device;
    });

    const next: ModbusAcquisitionState = {
      ...state,
      devices: modbusDevices,
      processing: false,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.getDevicesFailure, (state, action) => ({
    ...state,
    devices: [],
    errors: action.error,
    processing: false,
  })),

  //Select Device Action
  on(ModbusAcquisitionActions.selectDevice, (state, { data }) => {
    const device = state.devices.find((d) => d.id === data);

    const next: ModbusAcquisitionState = {
      ...state,
      selectedDevice: device,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.selectDeviceSuccess, (state, { data }) => ({
    ...state,
    selectedDevice: data,
  })),
  on(ModbusAcquisitionActions.selectDeviceFailure, (state, action) => ({
    ...state,
    selectedDevice: null,
    errors: action.error,
  })),

  // Start Device actions
  on(ModbusAcquisitionActions.startAcquisition, (state, { data }) => ({
    ...state,
    processing: true,
    isStarting: true,
  })),
  on(ModbusAcquisitionActions.startAcquisitionSuccess, (state, { data }) => {
    const newList = [...state.devices];
    let deviceSelected = state.selectedDevice;
    const device = newList.find((x) => x.id === data);

    if (device) {
      const index = newList.indexOf(device, 0);
      const newDevice = {
        ...device,
        state: ModbusBackendModel.DeviceState.Running,
      };
      newList[index] = newDevice;
      deviceSelected = newDevice;
    }

    const next: ModbusAcquisitionState = {
      ...state,
      devices: [...newList],
      selectedDevice: deviceSelected,
      processing: false,
      isStarting: false,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.startAcquisitionFailure, (state, { error }) => ({
    ...state,
    processing: false,
    isStarting: false,
  })),

  // Stop Device actions
  on(ModbusAcquisitionActions.stopAcquisition, (state, { data }) => ({
    ...state,
    processing: true,
    isStopping: true,
  })),
  on(ModbusAcquisitionActions.stopAcquisitionSuccess, (state, { data }) => {
    const newList = [...state.devices];
    let deviceSelected = state.selectedDevice;
    const device = newList.find((x) => x.id === data);
    if (device) {
      const index = newList.indexOf(device, 0);
      const newDevice = {
        ...device,
        state: ModbusBackendModel.DeviceState.Ready,
      };
      deviceSelected = newDevice;
      newList[index] = newDevice;
    }

    const next: ModbusAcquisitionState = {
      ...state,
      devices: [...newList],
      selectedDevice: deviceSelected,
      channelsData: {},
      processing: false,
      isStopping: false,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.stopAcquisitionFailure, (state, { error }) => ({
    ...state,
    processing: false,
    isStopping: false,
  })),

  // Delete Device actions
  on(ModbusAcquisitionActions.deleteDevice, (state, { data }) => ({
    ...state,
    processing: true,
  })),
  on(ModbusAcquisitionActions.deleteDeviceSuccess, (state, { data }) => {
    const newList = [...state.devices];
    const found = newList.find((x) => x.id === data);

    if (found) {
      const index = newList.indexOf(found, 0);
      newList.splice(index, 1);
    }

    let deviceSelected =
      state.selectedDevice === found ? newList[0] : state.selectedDevice;
    if (newList[0] === null || newList[0] === undefined) {
      deviceSelected = null;
    }

    const next: ModbusAcquisitionState = {
      ...state,
      devices: [...newList],
      selectedDevice: deviceSelected,
      processing: false,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.deleteDeviceFailure, (state, { error }) => ({
    ...state,
    error,
    processing: false,
  })),

  //ChannelData
  on(ModbusAcquisitionActions.getChannelData, (state, action) => ({
    ...state,
    processing: true,
  })),
  on(ModbusAcquisitionActions.getChannelDataSuccess, (state, { data }) => {
    const next: ModbusAcquisitionState = {
      ...state,
      channelsData: { ...state.channelsData },
      processing: false,
    };
    next.channelsData[data.deviceID] = data.channelData;

    return next;
  }),
  on(ModbusAcquisitionActions.getChannelDataFailure, (state, { error }) => ({
    ...state,
    error,
    processing: false,
  })),

  // Update Device actions
  on(ModbusAcquisitionActions.updateDevice, (state) => ({
    ...state,
    processing: true,
  })),
  on(ModbusAcquisitionActions.updateDeviceSuccess, (state, { data }) => {
    const newList = [...state.devices];
    const deviceIndex = newList.findIndex((x) => x.id === data.id);
    const updatedDevice = {
      ...data,
      configuration: {
        ...data.configuration,
        valid: true,
        equipments: data.configuration.equipments.map((equipment) => ({
          ...equipment,
          valid: true,
          channels: equipment.channels.map((channel) => ({
            ...channel,
            valid: true,
          })),
        })),
      },
    };

    if (deviceIndex !== -1) {
      newList[deviceIndex] = updatedDevice;
    }

    const next: ModbusAcquisitionState = {
      ...state,
      devices: newList,
      selectedDevice: updatedDevice,
      processing: false,
    };
    return next;
  }),
  on(ModbusAcquisitionActions.updateDeviceFailure, (state, { error }) => ({
    ...state,
    error,
    processing: false,
  })),

  on(ModbusAcquisitionActions.updateCurrentSelection, (state, { data }) => {
    const next: ModbusAcquisitionState = {
      ...state,
      selectedDevice: { ...data },
      processing: false,
    };
    return next;
  }),

  on(ModbusAcquisitionActions.selectEquipment, (state, { data }) => {
    const next: ModbusAcquisitionState = {
      ...state,
      selectedEquipment: { ...data },
    };
    return next;
  }),
);

export function reducer(
  state: ModbusAcquisitionState | undefined,
  action: Action,
): ModbusAcquisitionState {
  return modbusAcquisitionReducer(state, action);
}
