import { Routes } from '@angular/router';
import { RouteData } from 'src/app/app.routes';

export const plugin_routes: Routes = [
  { path: '', redirectTo: 'list', pathMatch: 'full' },
  {
    path: 'list',
    loadComponent: () =>
      import('./list/plugins-list.component').then(
        (mod) => mod.PluginsListComponent,
      ),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./new-plugin/new-plugin.component').then(
        (mod) => mod.NewPluginComponent,
      ),
    data: <RouteData>{
      name: 'New plugin',
      icon: 'new',
    },
  },
  {
    path: ':pluginId',
    loadComponent: () =>
      import('./plugin-details/plugin-details.component').then(
        (mod) => mod.PluginDetailsComponent,
      ),
    loadChildren: () =>
      import('./plugin-details/plugin-details.routes').then(
        (mod) => mod.plugin_details_routes,
      ),
  },
];
