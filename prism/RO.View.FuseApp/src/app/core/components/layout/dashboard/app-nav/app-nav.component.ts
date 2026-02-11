import {
  ChangeDetectionStrategy,
  Component,
  Input,
  ViewEncapsulation,
  inject,
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { IconModule } from '@sdo/web-components/icon';
import { AppItem, PageRouteDataHandler } from '@sdo/web-components/layout';

@Component({
  standalone: true,
  selector: 'sdo-app-nav',
  templateUrl: './app-nav.component.html',
  styleUrls: ['./app-nav.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
  imports: [CommonModule, IconModule, RouterModule],
})
export class AppNavComponent {
  public pageRouteDataHandler = inject(PageRouteDataHandler);

  @Input()
  public appItems: Array<AppItem>;

  public trackByFn(index: number, item: AppItem): Record<string, any> {
    return { index };
  }
}
