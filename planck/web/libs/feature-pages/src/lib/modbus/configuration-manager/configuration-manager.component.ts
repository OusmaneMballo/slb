import { Component, OnInit } from "@angular/core";
import { Observable, map } from "rxjs";

import { ButtonType } from "@sdo/web-components/button";
import {
  SdoCommonDialogService,
  CommonDialogConfig,
  SdoThemePalette,
} from "@sdo/web-components/core";
import { Column, TableConfig } from "@sdo/web-components/table";

import {
  DeviceConfigurationsStoreFacade,
  ModbusBackendModel,
} from "../../core";
import { getFormattedDateTime } from "../../shared/utils/common-util";

@Component({
  selector: "sdo-configuration-manager",
  templateUrl: "./configuration-manager.component.html",
  styleUrls: ["./configuration-manager.component.scss"],
})
export class ConfigurationManagerComponent implements OnInit {
  private dialogService: SdoCommonDialogService;
  private deviceConfigurationsStoreService: DeviceConfigurationsStoreFacade;

  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;
  protected config: TableConfig = {
    editType: null,
    enableSelectionByCheckbox: true,
    reorderRowsByDrag: false,
  };
  public columns: Column[] = [
    {
      field: {
        type: "text",
        label: "Name",
        name: "title",
      },
      editable: false,
    },
    {
      field: {
        type: "text",
        label: "Created",
        name: "createdAt",
      },
      editable: false,
    },
  ];

  /**
   * Observable of all configurations' array (without default)
   */
  public configurations$: Observable<ModbusBackendModel.DeviceConfiguration[]>;

  constructor(
    dialogService: SdoCommonDialogService,
    deviceConfigurationsStoreService: DeviceConfigurationsStoreFacade,
  ) {
    this.dialogService = dialogService;
    this.deviceConfigurationsStoreService = deviceConfigurationsStoreService;
  }

  public ngOnInit(): void {
    this.configurations$ = this.deviceConfigurationsStoreService
      .getConfigurationList()
      .pipe(
        map((data: ModbusBackendModel.DeviceConfiguration[]) =>
          data.map((item) => ({
            ...item,
            createdAt: getFormattedDateTime(item.createdAt),
          })),
        ),
      );
  }

  /**
   * Fires on change selected configurations
   */
  public onChangeSelection(
    selectedConfigurations: Array<ModbusBackendModel.DeviceConfiguration>,
  ): void {
    this.deviceConfigurationsStoreService.selectConfigurationsEvent(
      selectedConfigurations,
    );
  }

  /**
   * On import file open dialog to select configurations
   */
  public onImport(deviceConfiguration): void {
    if (deviceConfiguration) {
      const config: CommonDialogConfig = {
        title: "Configuration Upload",
        text: `Do you want to upload ${deviceConfiguration.title}?`,
        confirmButtonLabel: "Yes",
        cancelButtonLabel: "Cancel",
      };

      const confirmationHandler = () => {
        const deviceConfigurationRequest: ModbusBackendModel.CreateConfigurationRequest =
          {
            title: deviceConfiguration.title,
            configuration: JSON.stringify(deviceConfiguration.configuration),
          };
        this.deviceConfigurationsStoreService.createDeviceConfiguration(
          deviceConfigurationRequest,
        );
      };

      this.dialogService.openConfirmationDialog(config, confirmationHandler);
    }
  }
}
