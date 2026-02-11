import { FieldDescriptor } from '@sdo/web-components/field';

export interface CommentDialogSettings {
  title: string;
  submitButtonColor: string;
  submitButtonName: string;
  initialData: CommentDialogData;
  fieldDescriptors: Array<FieldDescriptor>;
}

export interface CommentDialogData {
  comment: string;
  approval: string;
}
