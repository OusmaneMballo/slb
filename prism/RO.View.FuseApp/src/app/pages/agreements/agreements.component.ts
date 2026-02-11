import { CommonModule } from '@angular/common';
import { Component, ViewEncapsulation } from '@angular/core';
import { RouterModule } from '@angular/router';
import { IconModule } from '@sdo/web-components/icon';
import { AppTitleDirective } from 'src/app/core/directives/portal.directive';

@Component({
  standalone: true,
  selector: 'sdo-agreements',
  templateUrl: './agreements.component.html',
  styleUrls: ['./agreements.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  imports: [CommonModule, RouterModule, IconModule, AppTitleDirective],
})
export class AgreementsComponent {
  protected links = [
    {
      name: 'Legal Compliance',
      description:
        'Legal compliance details the rules and regulations that the plugin teams need to follow in order to distribute the plugin.',
      path: 'https://wiki.slb.com/display/sdlcwiki/Legal+Compliance',
      pathTitle: 'Learn about legal compliance',
    },
    {
      name: 'Security Compliance',
      description:
        'Security compliance details the responsibilites of the plugin team to ensure security standards are met.',
      path: 'https://wiki.slb.com/display/sdlcwiki/Security+Compliance',
      pathTitle: 'Learn about security compliance',
    },
    {
      name: 'Operational Readiness',
      description:
        'Operational readiness details the framework and tools for continued sustainiance of the plugin through out its lifetime.',
      path: 'https://wiki.slb.com/display/sdlcwiki/Operational+Readiness',
      pathTitle: 'Read about operational readiness',
    },
    {
      name: 'Market readiness',
      description:
        'Market readiness details the build a go-to-market strategy for plugins.',
      path: 'https://wiki.slb.com/display/sdlcwiki/Market+readiness',
      pathTitle: 'Read about market readiness',
    },
  ];
}
