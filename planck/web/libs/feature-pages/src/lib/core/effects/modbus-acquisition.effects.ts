import { Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Action } from "@ngrx/store";
import { switchMap, catchError, filter, map, Observable, of } from "rxjs";
import { v4 as uuidv4 } from "uuid";

import { ActiveWellStoreFacade } from "@sdo/core";
import { ToastService, ToastLevel } from "@sdo/web-components/toast";

import { ModbusBackendModel } from "../models";
import { ModbusService } from "../services";
import { ModbusAcquisitionActions } from "../store/modbus";

@Injectable()
export class ModbusAcquisitionEffects {
  public getAllDevices$: Observable<Action>;
  public createDevice$: Observable<Action>;
  public updateDevice$: Observable<Action>;
  public deleteDevice$: Observable<Action>;
  public startDevice$: Observable<Action>;
  public stopDevice$: Observable<Action>;
  public getChannelData$: Observable<Action>;

  constructor(
    private actions$: Actions,
    private modbusService: ModbusService,
    private activeWellStoreFacade: ActiveWellStoreFacade,
    private toastService: ToastService,
  ) {
    this.createDevice$ = createEffect(() => this.createCreateDeviceEffect());
    this.updateDevice$ = createEffect(() => this.createUpdateDeviceEffect());
    this.getAllDevices$ = createEffect(() => this.createGetAllDevicesEffect());
    this.deleteDevice$ = createEffect(() => this.createDeleteDeviceEffect());
    this.startDevice$ = createEffect(() => this.createStartDeviceEffect());
    this.stopDevice$ = createEffect(() => this.createStopDeviceEffect());
    this.getChannelData$ = createEffect(() =>
      this.createGetChannelDataEffect(),
    );
  }

  private createCreateDeviceEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.createDevice),
      map((action) => action.data),
      switchMap((device: ModbusBackendModel.CreateDeviceRequest) => {
        return this.modbusService.createDevice(device).pipe(
          map((response) => {
            return ModbusAcquisitionActions.createDeviceSuccess({
              data: response.device,
            });
          }),
          catchError((error) => {
            this.toastService.showMessage({
              level: ToastLevel.Danger,
              message: "error while creating device...",
            });
            return of(
              ModbusAcquisitionActions.createDeviceFailure({
                error: [error.message],
              }),
            );
          }),
        );
      }),
    );
  }

  private createUpdateDeviceEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.updateDevice),
      map((action) => action.data),
      switchMap((device: ModbusBackendModel.UpdateDeviceRequest) => {
        return this.modbusService.updateDevice(device).pipe(
          map((response) => {
            const device = response.device;
            if (device.configuration?.equipments) {
              device.configuration.equipments =
                device.configuration.equipments.map((equipment) => {
                  return { ...equipment, internalId: uuidv4() };
                });
            }

            this.toastService.showMessage({
              level: ToastLevel.Success,
              message: `Device '${response.device.name}' updated.`,
            });
            return ModbusAcquisitionActions.updateDeviceSuccess({
              data: device,
            });
          }),
          catchError((error) => {
            this.toastService.showMessage({
              level: ToastLevel.Danger,
              message: "Error while updating device...",
            });
            return of(
              ModbusAcquisitionActions.updateDeviceFailure({
                error: [error.message],
              }),
            );
          }),
        );
      }),
    );
  }

  private createGetAllDevicesEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.getDevices),
      switchMap(() => {
        return this.activeWellStoreFacade.activeWellId$.pipe(
          filter((activeWellId) => !!activeWellId),
          map((activeWellId) => ({ wellId: activeWellId })),
        );
      }),
      switchMap(() =>
        this.modbusService.getDevices().pipe(
          map((response) => {
            const devices = response.devices.map((device) => {
              if (device.configuration?.equipments) {
                device.configuration.equipments =
                  device.configuration.equipments.map((equipment) => {
                    return { ...equipment, internalId: uuidv4() };
                  });
              }

              return device;
            });

            return ModbusAcquisitionActions.getDevicesSuccess({
              data: devices,
            });
          }),
          catchError((error) =>
            of(
              ModbusAcquisitionActions.getDevicesFailure({
                error: error.message,
              }),
            ),
          ),
        ),
      ),
    );
  }

  private createStartDeviceEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.startAcquisition),
      switchMap((action) => {
        const deviceId = action.data.DeviceId;
        return this.modbusService.startAcquisition(action.data).pipe(
          map((response: any) => {
            if (response) {
              this.toastService.showMessage({
                level: ToastLevel.Success,
                message: "Device Successfully started",
              });
              return ModbusAcquisitionActions.startAcquisitionSuccess({
                data: deviceId,
              });
            }
          }),
          catchError((error) => {
            this.toastService.showMessage({
              level: ToastLevel.Danger,
              message: "Error Starting Device",
            });
            return of(
              ModbusAcquisitionActions.startAcquisitionFailure({
                error: error.message,
              }),
            );
          }),
        );
      }),
    );
  }

  private createStopDeviceEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.stopAcquisition),
      switchMap((action) => {
        const deviceId = action.data.DeviceId;
        return this.modbusService.stopAcquisition(action.data).pipe(
          map((response: any) => {
            if (response?.result) {
              this.toastService.showMessage({
                level: ToastLevel.Success,
                message: "Device Successfully Stopped",
              });
              return ModbusAcquisitionActions.stopAcquisitionSuccess({
                data: deviceId,
              });
            }
          }),
          catchError((error) => {
            this.toastService.showMessage({
              level: ToastLevel.Danger,
              message: "Error Stopping Device",
            });
            return of(
              ModbusAcquisitionActions.stopAcquisitionFailure({
                error: error.message,
              }),
            );
          }),
        );
      }),
    );
  }

  private createDeleteDeviceEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.deleteDevice),
      switchMap((action) => {
        const deviceId = action.data.DeviceId;
        return this.modbusService.deleteDevice(action.data).pipe(
          map((_) => {
            return ModbusAcquisitionActions.deleteDeviceSuccess({
              data: deviceId,
            });
          }),
          catchError((error) => {
            this.toastService.showMessage({
              level: ToastLevel.Danger,
              message: "Error Deleting Device",
            });
            return of(
              ModbusAcquisitionActions.deleteDeviceFailure({
                error: error.message,
              }),
            );
          }),
        );
      }),
    );
  }

  private createGetChannelDataEffect(): Observable<Action> {
    return this.actions$.pipe(
      ofType(ModbusAcquisitionActions.getChannelData),
      switchMap((request) =>
        this.modbusService.getChannelData(request.data).pipe(
          map((response) => {
            return ModbusAcquisitionActions.getChannelDataSuccess({
              data: response,
            });
          }),
          catchError((error) =>
            of(
              ModbusAcquisitionActions.getChannelDataFailure({
                error: error.message,
              }),
            ),
          ),
        ),
      ),
    );
  }
}
