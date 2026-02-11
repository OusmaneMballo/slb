import { NgModule } from "@angular/core";

import {
  WEB_CORE_SIGNALR_CONFIG_STREAM,
  serviceConfigFactory,
  serviceConfigFactoryDependencies,
} from "@sdo/shell";

import { FeaturePagesModule } from "./feature-pages/feature-pages.module";

/**
 * This a federated module to serve features through webpack federation mechanism
 */
@NgModule({
  imports: [FeaturePagesModule],
  providers: [
    {
      provide: WEB_CORE_SIGNALR_CONFIG_STREAM,
      useFactory: serviceConfigFactory,
      deps: serviceConfigFactoryDependencies,
    },
  ],
})
export class PluginModule {}
