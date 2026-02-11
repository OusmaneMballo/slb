import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FieldModule } from '@sdo/web-components/field';
import { RoleType } from 'src/app/core/models';
import { UserInfoStore } from 'src/app/core/signal-stores';

@Component({
  standalone: true,
  selector: 'sdo-select-role',
  templateUrl: './select-role.component.html',
  styleUrls: ['./select-role.component.scss'],
  imports: [FieldModule, CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SelectRoleComponent {
  public readonly uis = inject(UserInfoStore);

  public onChange(value: RoleType): void {
    this.uis.setCurrentGroup(value);
  }
}
