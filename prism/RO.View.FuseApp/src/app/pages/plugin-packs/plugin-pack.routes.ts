import { Routes } from '@angular/router';
import { RouteData } from 'src/app/app.routes';

export const plugin_pack_routes: Routes = [
  { path: '', redirectTo: 'list', pathMatch: 'full' },
  {
    path: 'list',
    loadComponent: () =>
      import('./list/plugin-pack-list.component').then(
        (mod) => mod.PluginPackListComponent,
      ),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./new-plugin-pack/new-plugin-pack.component').then(
        (mod) => mod.NewPluginPackComponent,
      ),
    data: <RouteData>{
      name: 'New plugin pack',
      icon: 'new',
    },
  },
  {
    path: ':pluginPackId',
    loadComponent: () =>
      import('./plugin-pack-details/plugin-pack-details.component').then(
        (mod) => mod.PluginPackDetailsComponent,
      ),
    loadChildren: () =>
      import('./plugin-pack-details/plugin-pack-details.routes').then(
        (mod) => mod.plugin_pack_details_routes,
      ),
  },
];
