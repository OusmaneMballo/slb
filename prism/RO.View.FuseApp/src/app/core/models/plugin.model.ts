import { File } from './file.model';
import { Approval } from './approval.model';
import { PluginStatus } from './status.model';
import { TeamMember, User } from './user.model';
import { Comment } from './comments.model';
import { DateTime } from 'luxon';

interface Plugin {
  id: string;
  dloId: string;
  pluginId: string;
  name: string;
  overview: string;
  status: PluginStatus;
  platforms: string[];
  productChampion: string;
  projectManager: string;
  files: File[];
  createdDate: DateTime;
  modifiedDate: DateTime;
  submittedDate: DateTime;
  submittedBy: User;
  modifiedBy: User;
  createdBy: User;
  approvals: Approval[];
  comments: Comment[];
  team: TeamMember[];
}

export { Plugin };
