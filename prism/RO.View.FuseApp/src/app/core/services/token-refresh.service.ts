import { Injectable, effect, inject } from '@angular/core';
import { Subject, interval, switchMap, takeUntil } from 'rxjs';
import { AuthStore } from '../signal-stores/auth/auth.store';

@Injectable({ providedIn: 'root' })
export class TokenRefreshService {
  private stop$ = new Subject<void>();
  private start$ = new Subject<number>();
  private REFRESH_TIME: number = 10 * 60 * 1000;
  public readonly authStore = inject(AuthStore);
  constructor() {
    const refreshTimer = this.start$.pipe(
      switchMap((due: number) => interval(due).pipe(takeUntil(this.stop$))),
    );

    refreshTimer.subscribe(() => {
      console.info('Refreshing token...');
      this.authStore.loadToken();
    });

    effect(() => {
      this.stop();
      if (this.authStore.hasTokenExpired() && !this.authStore.loading())
        this.start(this.authStore.tokenMaxAge());
    });
  }

  public start(tokenMaxAge: number) {
    let dueTime = Math.max(
      tokenMaxAge * 1000 -
        Math.floor(this.REFRESH_TIME * (1 - Math.random() / 2)),
      0,
    );
    if (dueTime <= 0) dueTime = 50;
    this.start$.next(dueTime);
  }

  public stop() {
    this.stop$.next();
  }
}
