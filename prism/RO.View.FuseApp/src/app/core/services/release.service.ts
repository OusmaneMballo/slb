import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PluginService } from './plugin.service';

@Injectable({ providedIn: 'root' })
export class ReleaseService {
  constructor(
    private route: ActivatedRoute,
    private pluginService: PluginService,
  ) {
    //super('Release', serviceElementsFactory);
  }

  /*
   * public get release$() {
   *  return combineLatest([this.route.parent.params, this.route.params])
   *    .pipe(
   *      map(([parentParams, params]) =>
   *        parentParams['releaseId'] !== undefined
   *          ? parentParams['releaseId']
   *          : params['releaseId']
   *      )
   *    )
   *    .pipe(
   *      switchMap((releaseId) =>
   *        this.entities$.pipe(
   *          map(
   *            (releases) =>
   *              releases.filter((release) => release.id === releaseId)[0]
   *          )
   *        )
   *      )
   *    )
   *    .pipe(filter((release) => release !== undefined));
   */

  //console.log(this.route);

  /*
   *  return this.route.params.pipe(filter((params) => params['releaseId'] !== undefined)).pipe(switchMap((params) => this.getByKey(params['releaseId'])));
   * }
   */
}
