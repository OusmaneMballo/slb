import { Routes } from '@angular/router';
import { RouteData } from 'src/app/app.routes';
import { ReleaseInfoComponent } from './release-info/release-info.component';
import { ReleaseComponent } from './release.component';

export const release_routes: Routes = [
  {
    path: '',
    component: ReleaseComponent,
    data: <RouteData>{
      name: 'Release Information',
      icon: 'wellborespace',
      parent: 'releases',
    },
    children: [
      {
        path: ':buildId',
        component: ReleaseInfoComponent,

        data: <RouteData>{
          name: 'Release Information',
          icon: 'info',
          parent: 'releases',
        },
      },
    ],
  },
];
