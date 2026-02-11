import {
  ChangeDetectionStrategy,
  Component,
  ViewEncapsulation,
  OnInit,
  inject,
} from '@angular/core';
import { Observable, filter, map } from 'rxjs';

import { TagModule } from '@sdo/web-components/tag';
import { IconModule } from '@sdo/web-components/icon';
import { PipesModule } from '@sdo/web-components/pipes';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PortalModule, TemplatePortal } from '@angular/cdk/portal';
import { PortalService } from 'src/app/core/services/portal.service';
import { PortalType } from 'src/app/core/models/portal.model';

@Component({
  standalone: true,
  selector: 'sdo-app-title',
  templateUrl: './app-title.component.html',
  styleUrls: ['./app-title.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
  imports: [
    CommonModule,
    IconModule,
    TagModule,
    PipesModule,
    RouterModule,
    PortalModule,
  ],
})
export class AppTitleComponent implements OnInit {
  public readonly portalService = inject(PortalService);
  public portal$: Observable<TemplatePortal>;

  public ngOnInit(): void {
    this.portal$ = this.portalService.portal$
      .pipe(filter((p) => p.portalType === PortalType.AppTitle))
      .pipe(map((p) => p.templatePortal));
  }
}
