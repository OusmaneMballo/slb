import { Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Action } from "@ngrx/store";
import { Observable, map, switchMap, catchError, of, mergeMap } from "rxjs";

import { ToastActions } from "@sdo/core";
import { ToastLevel, ToastService } from "@sdo/web-components/toast";

import { Helpers } from "../../shared";
import { ModbusBackendModel } from "../models";
import { DeviceConfigurationsService as BackendService } from "../services/index";
import { DeviceConfigurationsActions } from "../store";

@Injectable()
export class DeviceConfigurationEffects {
  /**
   * Effect for connect device
   */
  public createDeviceConfiguration$: Observable<Action>;

  /**
   * Effect for getting all current device confiurations
   */
  public getDeviceConfigurations$: Observable<Action>;

  /**
   * Effect for getting all current devices
   */
  public updateMappingConfiguration$: Observable<Action>;

  /**
   * Effect for getting device acquisition info
   */
  public deleteDeviceConfiguration$: Observable<Action>;

  constructor(
    private actions$: Actions,
    private backendService: BackendService,
    private toastService: ToastService,
  ) {
    this.createDeviceConfiguration$ = createEffect(() =>
      this.actions$.pipe(
        ofType(DeviceConfigurationsActions.createDeviceConfiguration),
        map((action) => action.request),
        switchMap((config: ModbusBackendModel.CreateConfigurationRequest) => {
          return this.backendService.createDeviceConfiguration(config).pipe(
            map((response) => {
              this.toastService.showMessage({
                level: ToastLevel.Success,
                title: "Create device configuration",
                message: "New configuration successfully saved.",
              });
              return DeviceConfigurationsActions.createDeviceConfigurationSuccess(
                {
                  payload: response.configurationId,
                },
              );
            }),
            catchError((errorResponse) => {
              this.toastService.showMessage({
                level: ToastLevel.Danger,
                title: "Create device configuration",
                message: Helpers.getErrorMessage(errorResponse),
              });
              return of(
                DeviceConfigurationsActions.createDeviceConfigurationFailure({
                  error: Helpers.getErrorMessage(errorResponse),
                }),
              );
            }),
          );
        }),
        map((action) => action),
        switchMap(() =>
          this.backendService.getDeviceConfigurations().pipe(
            map((data) => {
              return DeviceConfigurationsActions.getDeviceConfigurationsSuccess(
                { payload: data.deviceConfigurations },
              );
            }),
            catchError((errorResponse) => {
              this.toastService.showMessage({
                level: ToastLevel.Danger,
                message: errorResponse?.error,
              });
              return of(
                DeviceConfigurationsActions.getDeviceConfigurationsFailure({
                  error: errorResponse.message,
                }),
              );
            }),
          ),
        ),
      ),
    );

    this.getDeviceConfigurations$ = createEffect(() =>
      this.actions$.pipe(
        ofType(DeviceConfigurationsActions.getDeviceConfigurations),
        map((action) => action),
        switchMap(() =>
          this.backendService.getDeviceConfigurations().pipe(
            map((data) => {
              return DeviceConfigurationsActions.getDeviceConfigurationsSuccess(
                { payload: data.deviceConfigurations },
              );
            }),
            catchError((errorResponse) => {
              this.toastService.showMessage({
                level: ToastLevel.Danger,
                message: Helpers.getErrorMessage(errorResponse),
              });
              return of(
                DeviceConfigurationsActions.getDeviceConfigurationsFailure({
                  error: Helpers.getErrorMessage(errorResponse),
                }),
              );
            }),
          ),
        ),
      ),
    );

    /*
     * this.updateMappingConfiguration$ = createEffect(() =>
     *     this.actions$.pipe(
     *       ofType(MappingConfigurationActions.updateMappingConfiguration),
     *       map((action) => action.request),
     *       switchMap((request: MappingConfiguration) =>
     *         this.backendService.updateMappingConfiguration(request).pipe(
     *           mergeMap((data) => [
     *             MappingConfigurationActions.updateMappingConfigurationSuccess({
     *               payload: data,
     *             }),
     *             MappingConfigurationActions.getMappingConfigurations(),
     *             ToastActions.showToast({
     *               toastMessage: {
     *                 level: ToastLevel.Success,
     *                 message: "Changes have been successfully saved.",
     *                 title: "Updating mapping configuration",
     *               },
     *             }),
     *           ]),
     *           catchError((errorResponse) => {
     *             this.toastService.showMessage({
     *               level: ToastLevel.Danger,
     *               message: errorResponse?.error,
     *             });
     *             return of(
     *               MappingConfigurationActions.updateMappingConfigurationFailure({
     *                 error: errorResponse.message,
     *               }),
     *             );
     *           }),
     *         ),
     *       ),
     *     ),
     *   );
     */

    this.deleteDeviceConfiguration$ = createEffect(() =>
      this.actions$.pipe(
        ofType(DeviceConfigurationsActions.deleteDeviceConfiguration),
        map((action) => action.deviceConfig),
        mergeMap((deviceConfig: ModbusBackendModel.DeviceConfiguration) =>
          this.backendService.deleteDeviceConfiguration(deviceConfig.id).pipe(
            switchMap(() => [
              DeviceConfigurationsActions.deleteDeviceConfigurationSuccess({
                id: deviceConfig.id,
              }),
              DeviceConfigurationsActions.getDeviceConfigurations(),
              ToastActions.showToast({
                toastMessage: {
                  level: ToastLevel.Success,
                  message: `Successfully deleted ${deviceConfig.title} configuration.`,
                  title: `Deleting ${deviceConfig.title} configuration`,
                },
              }),
            ]),
            catchError((errorResponse) => {
              this.toastService.showMessage({
                level: ToastLevel.Danger,
                message: errorResponse?.error,
              });
              return of(
                DeviceConfigurationsActions.deleteDeviceConfigurationFailure({
                  error: errorResponse.message,
                }),
              );
            }),
          ),
        ),
      ),
    );
  }
}
