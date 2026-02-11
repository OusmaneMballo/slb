import { TagType } from '@sdo/web-components/tag';
import { PluginStatus } from 'src/app/core/models/status.model';

export const getTagByPluginStatus = (status: PluginStatus) => {
  let tagType: TagType = TagType.New;
  switch (status) {
    case PluginStatus.New:
      tagType = TagType.New;
      break;
    case PluginStatus.ReadyForReview:
      tagType = TagType.BlindMode;
      break;
    case PluginStatus.Rejected:
      tagType = TagType.Beta;
      break;
    case PluginStatus.Accepted:
      tagType = TagType.Active;
      break;
  }

  return tagType;
};
