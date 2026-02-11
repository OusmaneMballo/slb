import { ChangeDetectorRef, Component, OnDestroy, OnInit } from "@angular/core";
import { MatButtonToggleChange } from "@angular/material/button-toggle";
import { ActivatedRoute, Router } from "@angular/router";
import { Observable, Subscription } from "rxjs";

import { ButtonType } from "@sdo/web-components/button";
import { CardState } from "@sdo/web-components/card";
import {
  SdoCommonDialogService,
  CommonDialogConfig,
  SdoThemePalette,
} from "@sdo/web-components/core";

import {
  DeviceConfigurationsStoreFacade,
  ModbusBackendModel,
  DevicesCheckerService,
  ModbusStoreFacade,
} from "../../core";
import { DeviceState } from "../../core/models/modbus";
import { Helpers } from "../../shared";

/**
 * Represent class for data source settings
 */
@Component({
  selector: "sdo-data-source-settings",
  templateUrl: "./data-source-settings.component.html",
  styleUrls: ["./data-source-settings.component.scss"],
})
export class DataSourceSettingsComponent implements OnInit, OnDestroy {
  public currentDevice: ModbusBackendModel.Device;
  public isStarting: boolean;
  public isStoping: boolean;
  public selectedEquipment: ModbusBackendModel.ModbusEquipment = null;

  public showSaveConfigButton: boolean;
  public configurationTitle: string;
  public configurationsList$: Observable<
    Array<ModbusBackendModel.DeviceConfiguration>
  >;
  public selectedConfiguration$: Observable<string>;
  public isSelectedPageConfigurationModified$: Observable<boolean>;
  public showPreview: boolean = false;
  public showPreviewButton: boolean = false;
  public selectedTab: any;

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  private subscription: Subscription = new Subscription();
  private busyChannels: ModbusBackendModel.BusyChannels[] = null;

  constructor(
    private router: Router,
    private activatedRoute: ActivatedRoute,
    private dialogService: SdoCommonDialogService,
    private modbusFacade: ModbusStoreFacade,
    private deviceConfigurationsFacade: DeviceConfigurationsStoreFacade,
    private devicesCheckerService: DevicesCheckerService,
    private cdRef: ChangeDetectorRef,
  ) {
    this.currentDevice = null;
  }

  public ngOnInit(): void {
    this.subscription.add(
      this.activatedRoute.params.subscribe(({ id }) => {
        this.modbusFacade.getDevices().subscribe((devices) => {
          if (devices.length > 0) {
            this.modbusFacade.selectDevice(id);
          }
        });
      }),
    );
    this.subscription.add(
      this.modbusFacade.getSelectedDevice().subscribe((device) => {
        if (device) {
          this.currentDevice = device;

          this.currentDevice.state === DeviceState.Running
            ? (this.showPreviewButton = true)
            : (this.showPreviewButton = false);
        }
      }),
    );
    this.subscription.add(
      this.modbusFacade.getIsStartingState().subscribe((data) => {
        this.isStarting = data;
      }),
    );
    this.subscription.add(
      this.modbusFacade.getIsStoppingState().subscribe((data) => {
        this.isStoping = data;
      }),
    );
    this.subscription.add(
      this.modbusFacade.getSelectedEquipment().subscribe((equipment) => {
        this.selectedEquipment = equipment;
        if (this.selectedEquipment?.channels) {
          this.showPreview = false;
          this.selectedTab = "channels";
        } else {
          this.selectedTab = this.selectedTab === "preview" ? "preview" : "";
        }
      }),
    );
    this.subscription.add(
      this.modbusFacade.getBusyChannels().subscribe((busyChannels) => {
        if (busyChannels) {
          this.busyChannels = busyChannels;
        }
      }),
    );

    this.configurationsList$ =
      this.deviceConfigurationsFacade.getConfigurationList();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
  public trackByEquipmentId(
    index: number,
    equipment: ModbusBackendModel.ModbusEquipment,
  ): string {
    return equipment.internalId;
  }

  public onBack(): void {
    this.goBack();
  }

  public onRemove(): void {
    this.openRemoveDialog();
  }

  public onTabChange($event: MatButtonToggleChange) {
    if ($event.value === "preview") {
      this.showPreview = true;
    } else {
      this.showPreview = false;
    }
  }

  public onApplyChanges(): void {
    if (!this.currentDevice) {
      return;
    }

    if (
      !this.devicesCheckerService.checkDeviceConfiguration(this.currentDevice)
    ) {
      this.dialogService.openPromptDialog({
        title: "Error",
        text: "Please fill all the fields in the equipment configuration. An equipment must contain at least one channel.",
        confirmButtonLabel: "OK",
      });
      return;
    }

    const request: ModbusBackendModel.UpdateDeviceRequest = {
      device: this.currentDevice,
    };
    this.modbusFacade.updateDevice(request);
  }

  private openRemoveDialog(): void {
    let title = "";
    let text = "";
    if (this.currentDevice.state === DeviceState.Running) {
      title = "Warning";
      text = `Device is acquiring data. Removing the device will stop the acquisition. <br/> <br/> Do you want to remove device ${this.currentDevice.name} ?`;
    } else {
      title = "Remove Device";
      text = `Do you want to remove device ${this.currentDevice.name} ?`;
    }

    const config: CommonDialogConfig = {
      title,
      text,
      confirmButtonLabel: "OK",
      cancelButtonLabel: "CANCEL",
    };

    const confirmationHandler = () => {
      const request: ModbusBackendModel.DeleteDeviceRequest = {
        DeviceId: this.currentDevice.id,
      };
      this.modbusFacade.deleteDevice(request);
      this.goBack();
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  private goBack(): void {
    this.modbusFacade.setSelectedEquipment(null);
    this.router.navigate(["../../"], {
      relativeTo: this.activatedRoute,
      queryParamsHandling: "merge",
    });
  }

  public onStopDevice() {
    if (this.selectedTab === "preview") {
      this.selectedTab = "";
    }

    this.modbusFacade.stopAcquisition(this.currentDevice.id);
    this.showPreview = false;
  }

  public saveConfiguration() {
    const deviceConfigurationRequest: ModbusBackendModel.CreateConfigurationRequest =
      {
        title: this.configurationTitle,
        configuration: JSON.stringify(this.currentDevice.configuration),
      };
    this.deviceConfigurationsFacade.createDeviceConfiguration(
      deviceConfigurationRequest,
    );
    this.showSaveConfigButton = false;
  }

  public onConfigurationChange(event: string) {
    if (event !== null) {
      this.subscription.add(
        this.configurationsList$.subscribe((configurations) => {
          const configSelected = configurations.find(
            (config) => config.id === event,
          );
          if (configSelected !== null) {
            const configJsonObj = JSON.parse(configSelected.configuration);
            const modbusConfig: ModbusBackendModel.ModbusConfig =
              JSON.parse(configJsonObj);
            const newDevice = {
              ...this.currentDevice,
              configuration: modbusConfig,
            };
            this.modbusFacade.updateCurrentDeviceEdition(
              newDevice,
              this.busyChannels,
            );
          }
        }),
      );
      this.showSaveConfigButton = false;
    }
  }

  public onCreateNewConfigurationEmit(event: string) {
    if (event !== null) {
      this.showSaveConfigButton = event !== "";
      this.configurationTitle = event;
    }
  }

  public onStartDevice() {
    this.modbusFacade.startAcquisition(this.currentDevice.id);
  }

  public startButtonDisabled(): boolean {
    if (
      this.currentDevice?.state === ModbusBackendModel.DeviceState.Running ||
      this.currentDevice?.state === ModbusBackendModel.DeviceState.Publishing ||
      this.currentDevice?.state === ModbusBackendModel.DeviceState.Draft
    ) {
      return true;
    }

    return false;
  }

  public stopButtonDisabled(): boolean {
    if (
      this.currentDevice?.state === ModbusBackendModel.DeviceState.Ready ||
      this.currentDevice?.state === ModbusBackendModel.DeviceState.Draft
    ) {
      return true;
    }

    return false;
  }

  public getTileLabel(deviceState: DeviceState): string {
    return Helpers.getTileLabel(deviceState);
  }

  public getTileState(deviceState: DeviceState): CardState {
    return Helpers.getTileState(deviceState);
  }

  public AddEquipment() {
    if (!this.currentDevice) {
      return;
    }

    const { updatedDevice, newEquipment } = Helpers.addEmptyEquipment(
      this.currentDevice,
    );
    this.currentDevice = updatedDevice;
    this.modbusFacade.updateCurrentDeviceEdition(this.currentDevice);
    this.modbusFacade.setSelectedEquipment(newEquipment);
  }

  public equipmentDeleted($event) {
    if (!this.currentDevice) {
      return;
    }

    if (this.selectedEquipment?.internalId === $event) {
      this.modbusFacade.setSelectedEquipment(null);
    }

    this.currentDevice = Helpers.removeEquipment(this.currentDevice, $event);

    this.modbusFacade.updateCurrentDeviceEdition(this.currentDevice);
    this.cdRef.detectChanges();
  }

  public equipmentUpdated($event) {
    if (!this.currentDevice || !$event) {
      return;
    }

    const newDevice = Helpers.updateEquipment(this.currentDevice, $event);
    this.modbusFacade.updateCurrentDeviceEdition(newDevice);
    this.cdRef.detectChanges();
  }

  public channelsUpdated($event: ModbusBackendModel.ModbusEquipment) {
    if (!this.currentDevice) {
      return;
    }

    const newDevice = Helpers.modifyChannels(
      this.currentDevice,
      $event.internalId,
      $event.channels,
    );
    this.modbusFacade.updateCurrentDeviceEdition(newDevice);
    this.cdRef.detectChanges();
  }

  public onShowPreview() {
    this.showPreview = !this.showPreview;

    this.cdRef.detectChanges();
  }
}
