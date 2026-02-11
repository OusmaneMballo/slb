import { ChangeDetectionStrategy, Component } from '@angular/core';

import { UserAssistanceContentComponent } from './user-assistance-content/user-assistance-content.component';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { DashboardHeaderToolbarModule } from '@sdo/web-components/layout';
import { IconModule } from '@sdo/web-components/icon';

/**
 * UserAssistanceItemComponent is a control to show a list of useful links for users
 */
@Component({
  standalone: true,
  selector: 'sdo-user-assistance-item',
  templateUrl: './user-assistance-item.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    MatIconModule,
    DashboardHeaderToolbarModule,
    IconModule,
  ],
})
export class UserAssistanceItemComponent {
  public component: typeof UserAssistanceContentComponent =
    UserAssistanceContentComponent;
}
