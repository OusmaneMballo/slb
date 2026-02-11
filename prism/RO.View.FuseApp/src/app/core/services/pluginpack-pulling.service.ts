import { Injectable, inject } from '@angular/core';
import { catchError, EMPTY, Subscription, tap, timer } from 'rxjs';

import { SinglePackStore } from 'src/app/core/signal-stores';

import { arePluginPacksDifferent } from '../../utils';
import { PluginPack } from '../models';

import { PluginPackService } from './plugin-pack.service';

@Injectable({ providedIn: 'root' })
export class PluginPackPullingService {
  public readonly cps = inject(SinglePackStore);

  private subscription: Subscription = undefined;
  private lastPlack: PluginPack = undefined;

  constructor(private pluginPackService: PluginPackService) {}

  public start(pluginId: string, rateInMillis: number): void {
    if (this.subscription) {
      this.stop();
    }

    this.lastPlack = undefined;
    this.subscription = new Subscription();
    this.subscription.add(
      timer(200, rateInMillis).subscribe(() => {
        if (pluginId) {
          this.pluginPackService
            .getPluginPackById(pluginId)
            .pipe(
              tap((plugin) => {
                this.checkIfPluginModified(plugin);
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

  private checkIfPluginModified(pack: PluginPack): void {
    if (pack === undefined) {
      return;
    }

    // check is status or approvals are different
    if (
      this.lastPlack === undefined ||
      arePluginPacksDifferent(this.lastPlack, pack)
    ) {
      this.cps.getPluginById(pack.id);
    }

    this.lastPlack = { ...pack };
  }
}
