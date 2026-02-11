import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { publishReplay, refCount } from "rxjs/operators";

import { ActiveWellStoreFacade } from "@sdo/core";

@Injectable()
export class CoreService {
  /**
   * If well is active stream
   */
  public isWellActive$: Observable<boolean>;

  constructor(activeWellStoreFacade: ActiveWellStoreFacade) {
    this.isWellActive$ = activeWellStoreFacade.isWellActive$.pipe(
      publishReplay(1),
      refCount(),
    );
  }
}
