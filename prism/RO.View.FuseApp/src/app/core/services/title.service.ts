import { Injectable, inject } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

import { ActivatedRoute } from '@angular/router';

@Injectable({
  providedIn: 'root',
})
export class TitleService {
  public readonly route = inject(ActivatedRoute);
  public pageTitle$: BehaviorSubject<string> = new BehaviorSubject<string>('');

  public setTitle(title: string) {
    this.pageTitle$.next(title);
  }
}
