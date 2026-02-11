export interface PendingBuild {
  pluginId: string;
  pluginName: string;
  builds: AttentionRequiredBuild[];
}

export interface AttentionRequiredBuild {
  buildId: string;
  buildName: string;
  buildVersion: string;
}
