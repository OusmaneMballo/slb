import { NgModule } from "@angular/core";

import { CoreModule, ModbusModule } from "@sdo/feature-pages";

/**
 * Enty point of all plugin modules. In most simple approach all plugin modules are loaded when plugin loads.
 *
 * CoreModule is optional and just illustrates how some common services could be shared across all plugin modules
 * SamplePageModule is a module which contains Sample component and configured routes to display it.
 * You could have more modules here if the plugin consists of many parts
 *
 * Keep in mind, plugin by itself is lazy-loaded so there is no need to register FeaturePagesModule for lazy-load.
 * But it's up to you to configure some child modules for lazy-loading if you need it.
 */
@NgModule({
  imports: [CoreModule, ModbusModule],
})
export class FeaturePagesModule {}
