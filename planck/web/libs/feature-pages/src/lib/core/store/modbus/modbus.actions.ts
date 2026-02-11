import { createAction, props } from "@ngrx/store";

import { ModbusBackendModel } from "../../models";

export const getDevices = createAction("[MODBUS] get devices");
export const getDevicesSuccess = createAction(
  "[MODBUS] get devices SUCCESS",
  props<{ data: ModbusBackendModel.Device[] }>(),
);
export const getDevicesFailure = createAction(
  "[MODBUS] get devices FAILURE",
  props<{ error: string[] }>(),
);

export const createDevice = createAction(
  "[MODBUS] create device",
  props<{ data: ModbusBackendModel.CreateDeviceRequest }>(),
);
export const createDeviceSuccess = createAction(
  "[MODBUS] create device SUCCESS",
  props<{ data: ModbusBackendModel.Device }>(),
);
export const createDeviceFailure = createAction(
  "[MODBUS] create device FAILURE",
  props<{ error: string[] }>(),
);

export const selectDevice = createAction(
  "[MODBUS] select device",
  props<{ data: string }>(),
);
export const selectDeviceSuccess = createAction(
  "[MODBUS] select device SUCCESS",
  props<{ data: ModbusBackendModel.Device }>(),
);
export const selectDeviceFailure = createAction(
  "[MODBUS] select device FAILURE",
  props<{ error: string[] }>(),
);

export const updateDevice = createAction(
  "[MODBUS] update device",
  props<{ data: ModbusBackendModel.UpdateDeviceRequest }>(),
);
export const updateDeviceSuccess = createAction(
  "[MODBUS] update device SUCCESS",
  props<{ data: ModbusBackendModel.Device }>(),
);
export const updateDeviceFailure = createAction(
  "[MODBUS] update device FAILURE",
  props<{ error: string[] }>(),
);

export const deleteDevice = createAction(
  "[MODBUS] delete device",
  props<{ data: ModbusBackendModel.DeleteDeviceRequest }>(),
);
export const deleteDeviceSuccess = createAction(
  "[MODBUS] delete device SUCCESS",
  props<{ data: string }>(),
);
export const deleteDeviceFailure = createAction(
  "[MODBUS] delete device FAILURE",
  props<{ error: string[] }>(),
);

export const startAcquisition = createAction(
  "[MODBUS] start device",
  props<{ data: ModbusBackendModel.StartRequest }>(),
);
export const startAcquisitionSuccess = createAction(
  "[MODBUS] start device SUCCESS",
  props<{ data: string }>(),
);
export const startAcquisitionFailure = createAction(
  "[MODBUS] start device FAILURE",
  props<{ error: string[] }>(),
);

export const stopAcquisition = createAction(
  "[MODBUS] stop device",
  props<{ data: ModbusBackendModel.StopRequest }>(),
);
export const stopAcquisitionSuccess = createAction(
  "[MODBUS] stop device SUCCESS",
  props<{ data: string }>(),
);
export const stopAcquisitionFailure = createAction(
  "[MODBUS] stop device FAILURE",
  props<{ error: string[] }>(),
);

export const getChannelData = createAction(
  "[MODBUS] get channel data",
  props<{ data: ModbusBackendModel.GetChannelDataRequest }>(),
);
export const getChannelDataSuccess = createAction(
  "[MODBUS] get channel data SUCCESS",
  props<{ data: ModbusBackendModel.GetChannelDataResponse }>(),
);
export const getChannelDataFailure = createAction(
  "[MODBUS] get channel data FAILURE",
  props<{ error: string[] }>(),
);

export const updateCurrentSelection = createAction(
  "[MODBUS] update current selection",
  props<{ data: ModbusBackendModel.Device }>(),
);

export const selectEquipment = createAction(
  "[MODBUS] select equipment",
  props<{ data: ModbusBackendModel.ModbusEquipment }>(),
);
