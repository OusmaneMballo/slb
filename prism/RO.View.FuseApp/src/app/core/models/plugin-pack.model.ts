import { FieldDescriptor } from '@sdo/web-components/field';

import { DateTime } from 'luxon';
import { User } from './user.model';
import { PluginStatus } from './status.model';
import { Approval } from './approval.model';

interface PluginPack {
  id: string;
  pluginId: string;
  name: string;
  plugins: string[];
  overview: string;
  status: PluginStatus;
  platforms: string[];
  expectedCompletionDate: DateTime;
  productChampion: string;
  projectManager: string;
  createdDate: DateTime;
  modifiedDate: DateTime;
  submittedDate: DateTime;
  submittedBy: User;
  modifiedBy: User;
  createdBy: User;
  dloId: string;
  approvals: Approval[];
  comments: Comment[];
  team: User[];
}

interface PluginPackCreateBuild {
  packId: string;
  version: string;
  shortDescription: string;
  fullDescription: string;
  tags: string[];
}

interface PluginPackDialogSettings {
  submitButtonColor: string;
  initialData: PluginPackDialogData;
  fieldDescriptors: Array<FieldDescriptor>;
}

interface PluginPackDialogData {
  version: string;
  shortDescription: string;
  fullDescription: string;
}

export {
  PluginPack,
  PluginPackCreateBuild,
  PluginPackDialogSettings,
  PluginPackDialogData,
};
