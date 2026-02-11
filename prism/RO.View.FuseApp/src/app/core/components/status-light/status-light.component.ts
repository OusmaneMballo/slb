import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { HealthIndicatorStatusModule } from '@sdo/web-components/health-indicator-status';
import { IconModule } from '@sdo/web-components/icon';
import { StateIndicatorModule } from '@sdo/web-components/state-indicator';

export enum LightStatus {
  Pending = 'pending',
  Approved = 'approved',
  Ready = 'ready',
  Rejected = 'rejected',
  New = 'new',
  Draft = 'draft',
  Warning = 'warning',
  Error = 'error',
  Alert = 'alert',
  Hidden = 'hidden',
}

export interface StatusInfo {
  title: string;
  status: LightStatus;
}

export enum IconSize {
  Small = 'small',
  Large = 'large',
  ExtraLarge = 'extra-large',
}

@Component({
  selector: 'sdo-status-light',
  standalone: true,
  imports: [
    CommonModule,
    StateIndicatorModule,
    HealthIndicatorStatusModule,
    IconModule,
  ],
  templateUrl: './status-light.component.html',
  styleUrls: ['./status-light.component.scss'],
})
export class StatusLightComponent {
  protected readonly StatusLightStatus: typeof LightStatus = LightStatus;
  public readonly IconSize = IconSize;

  @Input()
  public statusInfo: StatusInfo = {
    title: '',
    status: LightStatus.New,
  };

  @Input()
  public hideText: boolean = false;

  @Input()
  public iconSize: IconSize = IconSize.Small;
}
