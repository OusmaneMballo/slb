import { Injectable, inject } from '@angular/core';
import { catchError, EMPTY, Subscription, tap, timer } from 'rxjs';

import { SingleBuildStore } from 'src/app/core/signal-stores/index';

import { Build } from '../models';

import { BuildService } from './build.service';

@Injectable({ providedIn: 'root' })
export class BuildPullingService {
  public readonly sbs = inject(SingleBuildStore);

  private subscription: Subscription = undefined;
  private lastBuild: Build = undefined;

  constructor(private buildService: BuildService) {}

  public start(id: string, rateInMillis: number): void {
    if (this.subscription) {
      this.stop();
    }

    this.subscription = new Subscription();
    this.subscription.add(
      timer(1000, rateInMillis).subscribe(() => {
        if (id) {
          this.buildService
            .getBuildById(id)
            .pipe(
              tap((build) => {
                this.checkIfPluginModified(build);
              }),
              catchError(() => {
                return EMPTY;
              }),
            )
            .subscribe();
        }
      }),
    );
  }

  public stop(): void {
    this.subscription?.unsubscribe();
    this.subscription = undefined;
  }

  private checkIfPluginModified(build: Build): void {
    if (build === undefined) {
      return;
    }

    if (this.lastBuild?.releaseStatus !== build.releaseStatus) {
      this.sbs.updateReleaseStatus(build.releaseStatus);
    }

    this.lastBuild = build;
  }
}
