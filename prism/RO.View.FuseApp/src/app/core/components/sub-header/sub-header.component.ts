import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { AsyncLoaderModule } from '@sdo/web-components/async-loader';

import { ButtonType } from '@sdo/web-components/button';
import { SdoThemePalette } from '@sdo/web-components/core';
import { TagModule } from '@sdo/web-components/tag';
import {
  StatusInfo,
  StatusLightComponent,
} from '../status-light/status-light.component';

@Component({
  standalone: true,
  selector: 'sdo-sub-header',
  templateUrl: './sub-header.component.html',
  styleUrls: ['./sub-header.component.scss'],
  providers: [],
  imports: [CommonModule, TagModule, AsyncLoaderModule, StatusLightComponent],
})
export class SubHeaderComponent {
  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;

  @Input()
  public title: string;

  @Input()
  public statusInfo: StatusInfo;

  @Input()
  public subTitle: string;

  @Input()
  public loading: boolean;
}
