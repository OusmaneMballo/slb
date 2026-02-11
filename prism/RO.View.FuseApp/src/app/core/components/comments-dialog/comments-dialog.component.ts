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
  CommentDialogData,
  CommentDialogSettings,
} from 'src/app/core/models/comments-dialog.model';

@Component({
  standalone: true,
  selector: 'sdo-comments-dialog',
  templateUrl: './comments-dialog.component.html',
  styleUrls: ['./comments-dialog.component.scss'],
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
export class CommentsDialogComponent implements OnInit, AfterViewInit {
  public dialogSettings: CommentDialogSettings;

  @ViewChild('form', { static: true })
  protected formComponent: FormComponent<CommentDialogData>;

  protected isValid$: Observable<boolean>;

  constructor(
    private dialogRef: MatDialogRef<CommentsDialogComponent>,
    @Inject(MAT_DIALOG_DATA) dialogSettings: CommentDialogSettings,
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
    const commentDialogData: CommentDialogData = this.formComponent.value;
    this.dialogRef.close(commentDialogData);
  }
}
