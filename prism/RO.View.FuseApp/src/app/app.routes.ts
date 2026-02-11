import { Routes } from '@angular/router';

export interface RouteData {
  name?: string;
  icon?: string;
  isChild?: boolean;
  expanded?: boolean;
  children?: Array<string>;
}

export const routes: Routes = [
  { path: '', redirectTo: 'plugins', pathMatch: 'full' },
  {
    path: 'plugins',
    loadChildren: () =>
      import('../app/pages/plugins/plugin.routes').then(
        (mod) => mod.plugin_routes,
      ),
    data: <RouteData>{
      name: 'Plugins',
      icon: 'plugins',
    },
  },
  {
    path: 'plugin-packs',
    loadChildren: () =>
      import('../app/pages/plugin-packs/plugin-pack.routes').then(
        (mod) => mod.plugin_pack_routes,
      ),
    data: <RouteData>{
      name: 'Plugins Packs',
      icon: 'selected-package',
    },
  },
  {
    path: 'groups',
    loadComponent: () =>
      import('../app/pages/roles/roles.component').then(
        (mod) => mod.RolesComponent,
      ),
    data: <RouteData>{
      name: 'Users & Access',
      icon: 'locked',
    },
  },
  {
    path: 'agreements',
    loadComponent: () =>
      import('../app/pages/agreements/agreements.component').then(
        (mod) => mod.AgreementsComponent,
      ),
    data: <RouteData>{
      name: 'Compliance & Readiness',
      icon: 'approved-document',
    },
  },

  {
    path: '401',
    loadComponent: () =>
      import('../app/core/components/errors/unauthorized.component').then(
        (mod) => mod.UnauthorizedComponent,
      ),
  },
  {
    path: '**',
    loadComponent: () =>
      import('../app/core/components/errors/page-not-found.component').then(
        (mod) => mod.PageNotFoundComponent,
      ),
  },
];
