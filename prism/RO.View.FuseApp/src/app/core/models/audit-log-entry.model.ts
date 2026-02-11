import { DateTime } from 'luxon';
import { User } from './user.model';

export interface AuditLogEntry {
  entityId: string;
  entityType: string;
  message: string;
  user: User;
  date: DateTime;
  snapshot: string;
  snapshotType: string;
}
