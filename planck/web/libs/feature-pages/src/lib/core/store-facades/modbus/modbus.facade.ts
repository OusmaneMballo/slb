import { Injectable } from "@angular/core";
import { createSelector, Store } from "@ngrx/store";
import { Observable, distinctUntilChanged } from "rxjs";

import { ModbusBackendModel } from "../../models";
import { ModbusService, DevicesCheckerService } from "../../services";
import {
  ModbusAcquisitionActions,
  ModbusAcquisitionSelectors,
  getAcquisitionState,
} from "../../store";

@Injectable()
export class ModbusStoreFacade {
  private store: Store<ModbusService>;
  private setDeviceSelector;
  private setDeviceProcessedSelector;
  private startAcquisitionSelector;
  private stopAcquisitionSelector;
  private ListDevicesSelector;
  private ProcessingSelector;
  private deviceSelected;
  private channelDataSelector;
  private isStartingStateSelector;
  private isStoppingStateSelector;
  private deviceEditionSelector;
  private selectedEquipmentSelector;
  private busyChannelsSelector;

  constructor(
    store: Store<ModbusService>,
    private devicesCheckerService: DevicesCheckerService,
  ) {
    this.store = store;
    this.ListDevicesSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.getDevicesSelector,
    );
    this.ProcessingSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.getDevicesProcessingSelector,
    );
    this.deviceSelected = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.selectDeviceSelector,
    );
    this.channelDataSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.getDeviceChannelDataSelector,
    );
    this.isStartingStateSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.isStartingSelector,
    );
    this.isStoppingStateSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.isStoppingSelector,
    );
    this.selectedEquipmentSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.selectedEquipmentSelector,
    );
    this.busyChannelsSelector = createSelector(
      getAcquisitionState,
      ModbusAcquisitionSelectors.getBusyChannelsSelector,
    );
  }

  public createDevice(
    createDeviceRequest: ModbusBackendModel.CreateDeviceRequest,
  ) {
    this.store.dispatch(
      ModbusAcquisitionActions.createDevice({ data: createDeviceRequest }),
    );
  }

  public updateDevice(
    updateDeviceRequest: ModbusBackendModel.UpdateDeviceRequest,
  ) {
    this.store.dispatch(
      ModbusAcquisitionActions.updateDevice({ data: updateDeviceRequest }),
    );
  }

  public getAllDevices(): void {
    this.store.dispatch(ModbusAcquisitionActions.getDevices());
  }

  public deleteDevice(request: ModbusBackendModel.DeleteDeviceRequest) {
    this.store.dispatch(
      ModbusAcquisitionActions.deleteDevice({ data: request }),
    );
  }

  public startAcquisition(deviceId: string) {
    const request: ModbusBackendModel.StartRequest = { DeviceId: deviceId };
    this.store.dispatch(
      ModbusAcquisitionActions.startAcquisition({ data: request }),
    );
  }

  public stopAcquisition(deviceId: string) {
    const request: ModbusBackendModel.StopRequest = { DeviceId: deviceId };
    this.store.dispatch(
      ModbusAcquisitionActions.stopAcquisition({ data: request }),
    );
  }

  public selectDevice(deviceId: string) {
    this.store.dispatch(
      ModbusAcquisitionActions.selectDevice({ data: deviceId }),
    );
  }

  public get createDeviceResponse(): Observable<ModbusBackendModel.CreateDeviceResponse> {
    return this.store.select(this.setDeviceSelector);
  }

  public get getCreationDeviceStatus(): Observable<boolean> {
    return this.store.select(this.setDeviceProcessedSelector);
  }

  public get getStartAcquisitionResponse(): Observable<ModbusBackendModel.CreateDeviceResponse> {
    return this.store.select(this.startAcquisitionSelector);
  }

  public get getStopAcquisitionResponse(): Observable<ModbusBackendModel.CreateDeviceResponse> {
    return this.store.select(this.stopAcquisitionSelector);
  }

  public getDevices(): Observable<Array<ModbusBackendModel.Device>> {
    return this.store.select(this.ListDevicesSelector);
  }

  public getGetProcessingState(): Observable<boolean> {
    return this.store.select(this.ProcessingSelector);
  }

  public getSelectedDevice(): Observable<ModbusBackendModel.Device> {
    return this.store.select(this.deviceSelected);
  }

  public getChannelDataRequest(deviceID: string): void {
    const request: ModbusBackendModel.GetChannelDataRequest = { deviceID };
    this.store.dispatch(
      ModbusAcquisitionActions.getChannelData({ data: request }),
    );
  }

  public getChannelData(): Observable<ModbusBackendModel.ModbusChannelData[]> {
    return this.store.select(this.channelDataSelector);
  }

  public getIsStartingState(): Observable<boolean> {
    return this.store.select(this.isStartingStateSelector);
  }

  public getIsStoppingState(): Observable<boolean> {
    return this.store.select(this.isStoppingStateSelector);
  }

  public updateCurrentDeviceEdition(
    device: ModbusBackendModel.Device,
    busyChannels?: ModbusBackendModel.BusyChannels[],
  ) {
    const checkedDevice = this.devicesCheckerService.checkDeviceConfiguration(
      device,
      busyChannels,
    );
    this.store.dispatch(
      ModbusAcquisitionActions.updateCurrentSelection({ data: checkedDevice }),
    );
  }

  public getCurrentDeviceEdition(): Observable<ModbusBackendModel.Device> {
    return this.store.select(this.deviceEditionSelector);
  }

  public getSelectedEquipment(): Observable<ModbusBackendModel.ModbusEquipment> {
    return this.store.select(this.selectedEquipmentSelector);
  }

  public setSelectedEquipment(equipment: ModbusBackendModel.ModbusEquipment) {
    this.store.dispatch(
      ModbusAcquisitionActions.selectEquipment({ data: equipment }),
    );
  }

  public getBusyChannels(): Observable<ModbusBackendModel.BusyChannels[]> {
    return this.store
      .select(this.busyChannelsSelector)
      .pipe(distinctUntilChanged());
  }
}
