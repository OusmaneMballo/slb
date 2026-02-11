import {
  ChangeDetectionStrategy,
  Component,
  OnDestroy,
  OnInit,
} from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { Observable, Subscription } from "rxjs";

import { ButtonType } from "@sdo/web-components/button";
import {
  CommonDialogConfig,
  SdoCommonDialogService,
  SdoDialogConfig,
  SdoDialogRef,
  SdoThemePalette,
} from "@sdo/web-components/core";
import { JsonImportExportService } from "@sdo/web-components/json-import-export";

import {
  DeviceConfigurationsStoreFacade,
  ModbusBackendModel,
  ModbusStoreFacade,
} from "../../core";
import { AddSourceComponent } from "../add-source-dialog/add-source-dialog.component";

@Component({
  selector: "sdo-data-source-manager",
  templateUrl: "data-source-manager.component.html",
  styleUrls: ["./data-source-manager.component.scss"],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DataSourceManagerComponent implements OnInit, OnDestroy {
  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  private subscription: Subscription = new Subscription();

  /**
   * Should show loader or not
   */
  public isLoading$: Observable<boolean>;

  public dialogRef: SdoDialogRef<AddSourceComponent>;
  public selectedConfigurations: Array<ModbusBackendModel.DeviceConfiguration> =
    [];
  public selectedTab: string;

  constructor(
    private modbusFacade: ModbusStoreFacade,
    private dialogService: SdoCommonDialogService,
    private router: Router,
    private activatedRoute: ActivatedRoute,
    private configurationsStoreFacade: DeviceConfigurationsStoreFacade,
    private jsonImportExportService: JsonImportExportService,
  ) {}

  public ngOnInit(): void {
    this.isLoading$ = this.modbusFacade.getGetProcessingState();
    this.subscription.add(
      this.configurationsStoreFacade.selectedConfigurationsObservable$.subscribe(
        (configurations) => {
          this.selectedConfigurations = configurations;
        },
      ),
    );

    this.subscription.add(
      this.activatedRoute.firstChild.url.subscribe((urlSegments) => {
        this.selectedTab = urlSegments[0]?.path;
      }),
    );
  }

  public onConfigurations() {
    this.router.navigate(["./configurations"], {
      relativeTo: this.activatedRoute,
    });
  }

  /**
   * Callback for adding source
   * param type
   */
  public addSource(): void {
    this.dialogRef = this.dialogService.openCustomDialog(AddSourceComponent, <
      SdoDialogConfig
    >{
      data: undefined,
    });
    this.dialogRef.afterClosed().subscribe((parameters) => {
      if (parameters) {
        const request: ModbusBackendModel.CreateDeviceRequest = {
          name: parameters.data.DisplayName,
          tcpIpAddress: parameters.data.IpAddress,
          port: parameters.data.Port,
        };
        this.modbusFacade.createDevice(request);
      }
    });
  }

  /**
   * On remove button click open dialog to confirm action
   */
  public onRemoveConfiguration(): void {
    const config: CommonDialogConfig = {
      title: "Confirmation",
      text: "Do you want to remove selected configurations?<br/>You can't undo this action.",
      confirmButtonLabel: "Yes",
      cancelButtonLabel: "No",
    };
    const confirmationHandler = () => {
      this.removeSelectedConfigurations();
    };

    this.dialogService.openConfirmationDialog(config, confirmationHandler);
  }

  public removeSelectedConfigurations() {
    this.selectedConfigurations.forEach((config) => {
      this.configurationsStoreFacade.deleteDeviceConfiguration(config);
    });
  }

  public onExportConfiguration() {
    this.selectedConfigurations.forEach((config) => {
      const jsonConfig = JSON.parse(config.configuration);
      const modbusConfig: ModbusBackendModel.ModbusConfig =
        JSON.parse(jsonConfig);
      const configExporter = {
        title: config.title,
        configuration: modbusConfig,
      };

      this.jsonImportExportService.export(
        configExporter,
        `${configExporter.title}.json`,
      );
    });
  }

  public ngOnDestroy(): void {
    this.dialogRef?.close();
  }
}
