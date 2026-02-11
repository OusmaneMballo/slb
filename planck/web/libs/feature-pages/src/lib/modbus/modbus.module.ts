import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { RouterModule } from "@angular/router";

import { RouteData } from "@sdo/core";
import { NoDataWorkspaceModule } from "@sdo/web-components/no-data-workspace";
import { SlideToggleModule } from "@sdo/web-components/slide-toggle";

import { AddSourceComponent } from "./add-source-dialog/add-source-dialog.component";
import { ConfigurationManagerModule } from "./configuration-manager";
import { ConfigurationManagerComponent } from "./configuration-manager/configuration-manager.component";
import { DataSourceListComponent } from "./data-source-list/data-source-list.component";
import { DataSourceManagerComponent } from "./data-source-manager/data-source-manager.component";
import { ChannelDialogComponent } from "./data-source-settings/channel-dialog/channel-dialog.component";
import { ChannelListComponent } from "./data-source-settings/channel-list/channel-list.component";
import { ConfigurationDropdownComponent } from "./data-source-settings/configuration-dropdown/configuration-dropdown.component";
import { DataSourceSettingsComponent } from "./data-source-settings/data-source-settings.component";
import { DeviceComponent } from "./data-source-settings/device/device.component";
import { EquipmentComponent } from "./data-source-settings/equipment/equipment.component";
import { PreviewComponent } from "./data-source-settings/preview/preview.component";
import { ModbusComponent } from "./modbus.component";
import { CoreModule } from "../core";
import { SharedModule } from "../shared/shared.module";

@NgModule({
  declarations: [
    ModbusComponent,
    DataSourceManagerComponent,
    DataSourceListComponent,
    DataSourceSettingsComponent,
    AddSourceComponent,
    EquipmentComponent,
    ChannelListComponent,
    DeviceComponent,
    ConfigurationDropdownComponent,
    ChannelDialogComponent,
    PreviewComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    SharedModule,
    CoreModule,
    ConfigurationManagerModule,
    NoDataWorkspaceModule,
    SlideToggleModule,
    RouterModule.forChild([
      {
        path: "modbus-sources",
        component: ModbusComponent,
        data: <RouteData>{
          name: "Modbus",
          featureId: "page:modbus-sources",
        },
        children: [
          {
            path: "",
            component: DataSourceManagerComponent,
            children: [
              {
                path: "",
                redirectTo: "sources",
                pathMatch: "full",
              },
              {
                path: "sources",
                component: DataSourceListComponent,
                data: {
                  name: "Modbus Sources",
                },
              },
              {
                path: "configurations",
                component: ConfigurationManagerComponent,
                data: {
                  name: "Device Configurations",
                },
              },
            ],
          },
          {
            path: "settings/:id",
            component: DataSourceSettingsComponent,
            data: {
              name: "Modbus source settings",
            },
          },
        ],
      },
    ]),
  ],
  exports: [RouterModule],
})
export class ModbusModule {}
