import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";

import { JsonImportExportModule } from "@sdo/web-components/json-import-export";

import { ConfigurationImportComponent } from "./configuration-import/configuration-import.component";
import { ConfigurationManagerComponent } from "./configuration-manager.component";
import { SharedModule } from "../../shared";

@NgModule({
  declarations: [ConfigurationManagerComponent, ConfigurationImportComponent],
  imports: [CommonModule, SharedModule, JsonImportExportModule],
  exports: [ConfigurationManagerComponent, ConfigurationImportComponent],
})
export class ConfigurationManagerModule {}
