import { Injectable, inject } from '@angular/core';
import { catchError, EMPTY, Subscription, tap, timer } from 'rxjs';

import { SinglePluginStore } from 'src/app/core/signal-stores/plugins-stores/plugin/single-plugin.store';

import { arePluginsDifferent } from '../../utils';
import { Plugin } from '../models';

import { PluginService } from './plugin.service';

@Injectable({ providedIn: 'root' })
export class PluginPullingService {
  public readonly cps = inject(SinglePluginStore);

  private subscription: Subscription = undefined;
  private lastPlugin: Plugin = undefined;

  constructor(private pluginService: PluginService) {}

  public start(pluginId: string, rateInMillis: number): void {
    if (this.subscription) {
      this.stop();
    }

    this.lastPlugin = undefined;
    this.subscription = new Subscription();
    this.subscription.add(
      timer(200, rateInMillis).subscribe(() => {
        if (pluginId) {
          this.pluginService
            .getPluginById(pluginId)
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

  private checkIfPluginModified(plugin: Plugin): void {
    if (plugin === undefined) {
      return;
    }

    // check is status or approvals are different
    if (
      this.lastPlugin === undefined ||
      arePluginsDifferent(this.lastPlugin, plugin)
    ) {
      this.cps.getPluginById(plugin.id);
    }

    this.lastPlugin = { ...plugin };
  }
}
