import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  UntypedFormGroup,
  Validators,
} from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { DateTime } from 'luxon';

import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import { SdoThemePalette } from '@sdo/web-components/core';
import { DialogModule } from '@sdo/web-components/dialog';

import { Comment } from 'src/app/core/models/comments.model';

@Component({
  standalone: true,
  selector: 'sdo-add-comment',
  templateUrl: './add-comment.component.html',
  styleUrls: ['./add-comment.component.scss'],
  imports: [
    DialogModule,
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    ButtonModule,
    MatDialogModule,
    MatInputModule,
  ],
})
export class AddCommentComponent {
  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;

  public commentForm: UntypedFormGroup;

  constructor(
    private fb: FormBuilder,
    public dialogRef: MatDialogRef<AddCommentComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {
    this.commentForm = this.fb.group({
      comment: ['', Validators.required],
    });

    if (this.data.isOptional) {
      this.commentForm.get('comment').removeValidators(Validators.required);
    }
  }

  public onSubmit(commentForm: UntypedFormGroup): void {
    if (
      this.data.isOptional ||
      !this.commentForm.get('comment').hasError('required')
    ) {
      const { value }: UntypedFormGroup = commentForm;
      const comment = <Comment>{};
      comment.message = value.comment;
      comment.createdDate = DateTime.now();
      this.dialogRef.close({ comment });
    }
  }

  public cancel(): void {
    this.dialogRef.close(null);
  }
}
