import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Observable } from 'rxjs';

import { CommonModule } from '@angular/common';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';
import { DashboardDrawerModule } from '@sdo/web-components/layout';
import { IconModule } from '@sdo/web-components/icon';

@Component({
  standalone: true,
  selector: 'sdo-user-assistance-content',
  templateUrl: './user-assistance-content.component.html',
  styleUrls: ['./user-assistance-content.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, DashboardDrawerModule, IconModule, AsyncLoaderModule],
})
export class UserAssistanceContentComponent {
  public loading$: Observable<boolean>;
  protected links = [
    {
      name: 'How to guide',
      path: 'https://kind-pebble-0103e9910.3.azurestaticapps.net/master/Extensibility/fuse/introduction/',
    },
    {
      name: 'Extensibility overview',
      path: 'https://kind-pebble-0103e9910.3.azurestaticapps.net/master/Extensibility/introduction/',
    },
    {
      name: 'Governance process',
      path: 'https://kind-pebble-0103e9910.3.azurestaticapps.net/master/Extensibility/governance/',
    },
    {
      name: 'FAQs',
      path: 'https://kind-pebble-0103e9910.3.azurestaticapps.net/master/Extensibility/faq/bad-plugin-block-localhost/',
    },
  ];
}
