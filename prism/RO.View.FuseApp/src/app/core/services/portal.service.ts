import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { PortalContent, PortalType } from '../models/portal.model';

@Injectable({ providedIn: 'root' })
export class PortalService {
  private activePortal = new BehaviorSubject<PortalContent>(
    new PortalContent(PortalType.AppTitle, null),
  );

  public get portal$() {
    return this.activePortal.asObservable();
  }

  public setPortal(portalContent: PortalContent) {
    this.activePortal.next(portalContent);
  }
}
