import { Injectable } from "@angular/core";
import { createSelector, Store } from "@ngrx/store";
import { Observable, Subject } from "rxjs";
import { distinctUntilChanged } from "rxjs/operators";

import { ModbusBackendModel } from "../../models";
import {
  DeviceConfigurationsActions,
  DeviceConfigurationsModels,
  DeviceConfigurationsSelectors,
  getDeviceConfigurationsState,
  State,
} from "../../store";

@Injectable()
export class DeviceConfigurationsStoreFacade {
  private store$: Store<State>;

  /**
   * Return observable from state
   */
  public dataSourceState$: Observable<DeviceConfigurationsModels.DeviceConfigurationsState>;

  /**
   * Return observable from isLoading property of state
   */
  public isLoading$: Observable<boolean>;

  /**
   * Return observable from isLoading property of state
   */
  public listDeviceConfigurations$: Observable<
    Array<ModbusBackendModel.DeviceConfiguration>
  >;

  private selectedConfigurations: Subject<
    Array<ModbusBackendModel.DeviceConfiguration>
  > = new Subject<Array<ModbusBackendModel.DeviceConfiguration>>();
  public selectedConfigurationsObservable$ =
    this.selectedConfigurations.asObservable();

  constructor(store$: Store<State>) {
    this.store$ = store$;

    this.dataSourceState$ = this.store$
      .select(getDeviceConfigurationsState)
      .pipe(distinctUntilChanged());

    this.isLoading$ = this.store$.select(
      createSelector(
        getDeviceConfigurationsState,
        DeviceConfigurationsSelectors.getLoadingState,
      ),
    );

    this.listDeviceConfigurations$ = this.store$.select(
      createSelector(
        getDeviceConfigurationsState,
        DeviceConfigurationsSelectors.getConfigurationList,
      ),
    );
  }

  public selectConfigurationsEvent(
    configurations: Array<ModbusBackendModel.DeviceConfiguration>,
  ): void {
    this.selectedConfigurations.next(configurations);
  }

  /**
   * Dispatch action to create Mapping Configuration
   * param configuration
   */
  public createDeviceConfiguration(
    configuration: ModbusBackendModel.CreateConfigurationRequest,
  ): void {
    this.store$.dispatch(
      DeviceConfigurationsActions.createDeviceConfiguration({
        request: configuration,
      }),
    );
  }

  /**
   * Dispatch action to get device configurations
   * param userName
   */
  public getDeviceConfigurationsState(): Observable<
    Array<ModbusBackendModel.DeviceConfiguration>
  > {
    return this.listDeviceConfigurations$;
  }

  /**
   * Return all device configurations
   */
  public getConfigurationList(): Observable<
    Array<ModbusBackendModel.DeviceConfiguration>
  > {
    this.store$.dispatch(DeviceConfigurationsActions.getDeviceConfigurations());
    return this.listDeviceConfigurations$;
  }

  /**
   * Dispatch action to update Mapping Configuration
   * param configuration
   */
  public updateDeviceConfiguration(
    configuration: ModbusBackendModel.DeviceConfiguration,
  ): void {
    this.store$.dispatch(
      DeviceConfigurationsActions.updateDeviceConfiguration({
        request: configuration,
      }),
    );
  }

  /**
   * Dispatch action to delete Mapping Configuration
   * param id
   */
  public deleteDeviceConfiguration(
    deviceConfig: ModbusBackendModel.DeviceConfiguration,
  ): void {
    this.store$.dispatch(
      DeviceConfigurationsActions.deleteDeviceConfiguration({ deviceConfig }),
    );
  }
}
