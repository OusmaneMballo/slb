import { DateTime } from 'luxon';
import { User } from './user.model';

export interface Attachment {
  id: string;
  parentId: string;
  formData: FormData;
  name: string;
  description: string;
  fileId: string;
  length: number;
  createdDate: DateTime;
  createdBy: User;
  deletedDate?: DateTime;
  deletedBy?: User;
}

export interface Upload {
  parentId: string;
  formData: FormData;
}
