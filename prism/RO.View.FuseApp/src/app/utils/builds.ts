import { Build } from '../core/models';

export function sortBuildsByCreatedDate(builds: Build[]): Build[] {
  return builds.sort(
    (a, b) =>
      new Date(b.createdDate.toString()).getTime() -
      new Date(a.createdDate.toString()).getTime(),
  );
}
