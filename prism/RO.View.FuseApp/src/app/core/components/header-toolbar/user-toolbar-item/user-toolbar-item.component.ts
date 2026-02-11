import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { DashboardHeaderToolbarModule } from '@sdo/web-components/layout';
import { UserInfoComponent } from './user-info/user-info.component';
import { IconModule } from '@sdo/web-components/icon';

@Component({
  standalone: true,
  selector: 'sdo-user-toolbar-item',
  templateUrl: './user-toolbar-item.component.html',
  styleUrls: ['./user-toolbar-item.component.scss'],
  imports: [CommonModule, DashboardHeaderToolbarModule, IconModule],
})
export class UserToolbarItemComponent {
  public component: typeof UserInfoComponent = UserInfoComponent;
}
