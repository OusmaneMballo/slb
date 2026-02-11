import { Build } from './build.model';

export interface BuildByRelease {
  releaseGroups: { [key: string]: Build[] };
  keys: string[];
}
