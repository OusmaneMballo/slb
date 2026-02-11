import { NgModule } from "@angular/core";
import { EffectsModule } from "@ngrx/effects";
import {
  RouterStateSerializer,
  StoreRouterConnectingModule,
} from "@ngrx/router-store";
import { StoreModule } from "@ngrx/store";

import { effects } from "./effects";
import { MergedRouterStateSerializer } from "./services/merged-route-serializer.service";
import { ServiceModule } from "./services/services.module";
import { moduleStateName, reducers } from "./store";
import { CoreStoreFacadesModule } from "./store-facades/store-facades.module";
import { UtilityModule } from "./utility/utility.module";

@NgModule({
  imports: [
    ServiceModule,
    CoreStoreFacadesModule,
    UtilityModule,
    StoreModule.forFeature(moduleStateName, reducers),
    EffectsModule.forFeature(effects),
    StoreRouterConnectingModule.forRoot(),
  ],
  providers: [
    {
      provide: RouterStateSerializer,
      useClass: MergedRouterStateSerializer,
    },
  ],
})
export class CoreModule {}
