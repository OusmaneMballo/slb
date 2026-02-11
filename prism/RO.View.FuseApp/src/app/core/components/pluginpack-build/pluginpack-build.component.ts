import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  Component,
  Inject,
  OnInit,
  ViewChild,
} from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatLegacyButtonModule as MatButtonModule } from '@angular/material/legacy-button';
import {
  MAT_LEGACY_DIALOG_DATA as MAT_DIALOG_DATA,
  MatLegacyDialogModule as MatDialogModule,
  MatLegacyDialogRef as MatDialogRef,
} from '@angular/material/legacy-dialog';
import { MatLegacyFormFieldModule as MatFormFieldModule } from '@angular/material/legacy-form-field';
import { MatLegacyInputModule as MatInputModule } from '@angular/material/legacy-input';
import { ButtonModule } from '@sdo/web-components/button';
import { DialogModule } from '@sdo/web-components/dialog';
import {
  FieldModule,
  FieldValidationModule,
  FormComponent,
} from '@sdo/web-components/field';
import { IconModule } from '@sdo/web-components/icon';

import { TextEditorModule } from '@sdo/web-components/text-editor';
import { Observable } from 'rxjs';
import {
  PluginPackDialogSettings,
  PluginPackDialogData,
} from 'src/app/core/models';

@Component({
  standalone: true,
  selector: 'sdo-pluginpack-build-dialog',
  templateUrl: './pluginpack-build.component.html',
  styleUrls: ['./pluginpack-build.component.scss'],
  imports: [
    CommonModule,
    MatInputModule,
    MatFormFieldModule,
    ReactiveFormsModule,
    ButtonModule,
    MatButtonModule,
    IconModule,
    FormsModule,
    DialogModule,
    MatDialogModule,
    FieldModule,
    FieldValidationModule,
    TextEditorModule,
  ],
})
export class PluginPackBuildDialogComponent implements OnInit, AfterViewInit {
  public dialogSettings: PluginPackDialogSettings;

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<PluginPackDialogData>;

  protected isValid$: Observable<boolean>;

  constructor(
    private dialogRef: MatDialogRef<PluginPackBuildDialogComponent>,
    @Inject(MAT_DIALOG_DATA) dialogSettings: PluginPackDialogSettings,
  ) {
    this.dialogSettings = dialogSettings;
  }

  public ngAfterViewInit(): void {
    this.formComponent.dynamicFieldDescriptors =
      this.dialogSettings.fieldDescriptors;
  }

  public ngOnInit(): void {
    if (this.formComponent) {
      this.isValid$ = this.formComponent.isValid$;
    }
  }

  public onSubmit() {
    const data: PluginPackDialogData = this.formComponent.value;
    this.dialogRef.close(data);
  }
}
