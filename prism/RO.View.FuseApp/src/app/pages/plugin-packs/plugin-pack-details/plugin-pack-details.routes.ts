import { Routes } from '@angular/router';
import { RouteData } from 'src/app/app.routes';

export const plugin_pack_details_routes: Routes = [
  { path: '', redirectTo: 'info', pathMatch: 'full' },
  {
    path: 'info',
    loadComponent: () =>
      import('./plugin-pack-info/plugin-pack-info.component').then(
        (mod) => mod.PluginPackInfoComponent,
      ),
    data: <RouteData>{
      name: 'Registration',
      icon: 'document-manager',
    },
  },
  {
    path: 'builds',
    loadComponent: () =>
      import('./builds/list/builds.component').then(
        (mod) => mod.BuildsComponent,
      ),
    data: <RouteData>{
      name: 'Builds',
      icon: 'wellborespace',
    },
  },
  {
    path: 'releases',
    loadChildren: () =>
      import('./release/release.routes').then((mod) => mod.release_routes),
    data: <RouteData>{
      name: 'Release Information',
      icon: 'product-inventory',
    },
  },
  {
    path: 'archive',
    loadComponent: () =>
      import('./builds/archived-builds/archived-builds.component').then(
        (mod) => mod.ArchivedBuildsComponent,
      ),
    data: <RouteData>{
      name: 'Archive',
      icon: 'selected-package',
    },
  },
  {
    path: 'timeline',
    loadComponent: () =>
      import('./platform-releases/platform-releases.component').then(
        (mod) => mod.PlatformReleasesComponent,
      ),
    data: <RouteData>{
      name: 'Release Compatibility',
      icon: 'time-plot',
    },
  },
  {
    path: 'notfound',
    loadComponent: () =>
      import('../../../core/components/errors/plugin-not-found.component').then(
        (mod) => mod.PluginNotFoundComponent,
      ),
  },
];
