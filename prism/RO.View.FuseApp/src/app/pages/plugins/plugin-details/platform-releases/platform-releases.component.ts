import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActionBarModule } from '@sdo/web-components/action-bar';
import { ButtonModule, ButtonType } from '@sdo/web-components/button';
import { SdoThemePalette } from '@sdo/web-components/core';
import { PageRouteDataHandler } from '@sdo/web-components/layout';
import { PageWithActionBarModule } from '@sdo/web-components/page-with-action-bar';
import { PlatformPluginReleasesStore } from 'src/app/core/signal-stores/platform-pluing-releases/platform-plugin-releases.store';
import { SubHeaderComponent } from '../../../../core/components';
import { TimeLineComponent } from '../../../../core/components/time-line/time-line.component';

@Component({
  standalone: true,
  selector: 'sdo-platform-releases',
  templateUrl: './platform-releases.component.html',
  styleUrls: ['./platform-releases.component.scss'],
  imports: [
    CommonModule,
    PageWithActionBarModule,
    ActionBarModule,
    ButtonModule,
    TimeLineComponent,
    SubHeaderComponent,
  ],
})
export class PlatformReleasesComponent {
  public readonly pageDataHandler = inject(PageRouteDataHandler);
  public readonly ppss = inject(PlatformPluginReleasesStore);
  public readonly ButtonType = ButtonType;
  public readonly SdoThemePalette = SdoThemePalette;
}
