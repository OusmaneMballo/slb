import { FieldDescriptor } from '@sdo/web-components/field';
import { RoleType } from './role.model';
import { User } from './user.model';

export interface AddUserDialogSettings {
  title: string;
  submitButtonColor: string;
  submitButtonName: string;
  initialData?: AddUserDialogData;
  fieldDescriptors: Array<FieldDescriptor>;
  editMode?: boolean;
}

export interface AddUserDialogData {
  user: User;
  selectedRoles: string[] | RoleType[];
}
