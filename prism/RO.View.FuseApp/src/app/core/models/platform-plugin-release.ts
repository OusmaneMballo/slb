import { Build } from './build.model';

export interface PluginRelease {
  platformVersion: string;
  plugin: Build;
}

export interface PlatformPluginRelease {
  drillOps: PluginRelease[];
  connectBHA: PluginRelease[];
}

export interface PlatformReleaseMap {
  [platformVersion: string]: PluginReleaseMap;
}

export interface PluginReleaseMap {
  [pluginVersion: string]: PlatformMap;
}

export interface PlatformMap {
  [platform: string]: Build;
}
