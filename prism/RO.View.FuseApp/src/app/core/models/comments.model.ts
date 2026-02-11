import { User } from './user.model';
import { DateTime } from 'luxon';

export interface Comment {
  message: string;
  user: User;
  createdDate?: DateTime;
}
