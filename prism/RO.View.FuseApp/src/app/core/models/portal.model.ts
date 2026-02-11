import { TemplatePortal } from '@angular/cdk/portal';

export enum PortalType {
  AppTitle = 'appTitle',
}

export class PortalContent {
  public portalType: PortalType;
  public templatePortal: TemplatePortal;

  constructor(portalType: PortalType, templatePortal: TemplatePortal) {
    this.portalType = portalType;
    this.templatePortal = templatePortal;
  }
}
