import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StateIndicatorModule } from '@sdo/web-components/state-indicator';
import { HealthIndicatorStatusModule } from '@sdo/web-components/health-indicator-status';
import { IconModule } from '@sdo/web-components/icon';
import { CardModule } from '@sdo/web-components/card';
import {
  LightStatus,
  StatusInfo,
  StatusLightComponent,
} from '../status-light/status-light.component';

@Component({
  selector: 'sdo-status-light-card',
  standalone: true,
  templateUrl: './status-light-card.component.html',
  styleUrls: ['./status-light-card.component.scss'],
  imports: [
    CommonModule,
    StateIndicatorModule,
    HealthIndicatorStatusModule,
    IconModule,
    CardModule,
    StatusLightComponent,
  ],
})
export class StatusLightCardComponent {
  protected readonly StatusLightStatus: typeof LightStatus = LightStatus;

  @Input()
  public statusInfo: StatusInfo = {
    title: '',
    status: LightStatus.New,
  };
}
