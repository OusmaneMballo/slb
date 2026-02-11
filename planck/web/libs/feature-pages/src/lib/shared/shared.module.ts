/* eslint-disable @typescript-eslint/no-explicit-any */
import { PortalModule } from "@angular/cdk/portal";
import { NgModule } from "@angular/core";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { MatButtonModule } from "@angular/material/button";
import { MatButtonToggleModule } from "@angular/material/button-toggle";
import { MatCheckboxModule } from "@angular/material/checkbox";
import { MatDialogModule } from "@angular/material/dialog";
import { MatExpansionModule } from "@angular/material/expansion";
import { MatIconModule } from "@angular/material/icon";
import { MatLegacyAutocompleteModule as MatAutocompleteModule } from "@angular/material/legacy-autocomplete";
import { MatLegacyFormFieldModule as MatFormFieldModule } from "@angular/material/legacy-form-field";
import { MatLegacyInputModule as MatInputModule } from "@angular/material/legacy-input";
import { MatLegacyListModule as MatListModule } from "@angular/material/legacy-list";
import { MatLegacySelectModule as MatSelectModule } from "@angular/material/legacy-select";
import { MatSortModule } from "@angular/material/sort";

import { SharedModule as CoreSharedModule } from "@sdo/core";
import { ActionBarModule } from "@sdo/web-components/action-bar";
import { AsyncLoaderModule } from "@sdo/web-components/async-loader";
import { ButtonModule } from "@sdo/web-components/button";
import { ButtonToggleModule } from "@sdo/web-components/button-toggle";
import { CardModule } from "@sdo/web-components/card";
import { DialogModule } from "@sdo/web-components/dialog";
import { FieldModule, FieldValidationModule } from "@sdo/web-components/field";
import { FileUploadModule } from "@sdo/web-components/file-upload";
import { IconModule } from "@sdo/web-components/icon";
import { MenuModule } from "@sdo/web-components/menu";
import { NoDataWorkspaceModule } from "@sdo/web-components/no-data-workspace";
import { PageWithActionBarModule } from "@sdo/web-components/page-with-action-bar";
import { SlideToggleModule } from "@sdo/web-components/slide-toggle";
import { StateIndicatorModule } from "@sdo/web-components/state-indicator";
import { TableModule } from "@sdo/web-components/table";
import { ToastModule } from "@sdo/web-components/toast";
import { TooltipModule } from "@sdo/web-components/tooltip";

const reexportedModules: any[] = [
  PageWithActionBarModule,
  ActionBarModule,
  CardModule,
  SlideToggleModule,
  CoreSharedModule,
  FormsModule,
  ReactiveFormsModule,
  ButtonModule,
  MatButtonModule,
  MatButtonToggleModule,
  MatExpansionModule,
  MatIconModule,
  MatCheckboxModule,
  MatDialogModule,
  MatSortModule,
  MenuModule,
  DialogModule,
  MatListModule,
  MatFormFieldModule,
  MatInputModule,
  MatSelectModule,
  MatAutocompleteModule,
  NoDataWorkspaceModule,
  PortalModule,
  FileUploadModule,
  ToastModule.forRoot(),
  AsyncLoaderModule,
  StateIndicatorModule,
  IconModule,
  TableModule,
  FieldModule,
  FieldValidationModule,
  TooltipModule,
  ButtonToggleModule,
];

@NgModule({
  imports: [...reexportedModules],
  exports: [...reexportedModules],
})
export class SharedModule {}
