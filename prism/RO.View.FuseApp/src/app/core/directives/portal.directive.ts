import { TemplatePortal } from '@angular/cdk/portal';
import {
  Directive,
  OnInit,
  TemplateRef,
  ViewContainerRef,
  inject,
} from '@angular/core';
import { PortalService } from '../services/portal.service';
import { PortalContent, PortalType } from '../models/portal.model';

@Directive({
  standalone: true,
  selector: '[appTitle]',
})
export class AppTitleDirective implements OnInit {
  public readonly portalService = inject(PortalService);

  constructor(
    private templateRef: TemplateRef<any>,
    private viewContainerRef: ViewContainerRef,
  ) {}

  public ngOnInit() {
    const templatePortal = new TemplatePortal(
      this.templateRef,
      this.viewContainerRef,
    );
    this.portalService.setPortal(
      new PortalContent(PortalType.AppTitle, templatePortal),
    );
  }
}
