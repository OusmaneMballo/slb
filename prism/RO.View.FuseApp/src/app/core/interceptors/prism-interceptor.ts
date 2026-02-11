import {
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
} from '@angular/common/http';
import { Injectable, inject, isDevMode } from '@angular/core';

import { EMPTY, Observable } from 'rxjs';

import { UUID } from '../services/util';
import { AuthStore } from '../signal-stores/auth/auth.store';

export const AUTH_HEADER = 'authorization';
const FUSE_LOGOUT = 'logout';
const CORRELATION_HEADER = 'x-correlation-id';
const SOURCE_HEADER = 'x-source-id';
const PRISM_SERVICE_NAME_REGEX = /^\/?slb\.prism\.\w+\.\w+\.\w+-\d+/i;

@Injectable({ providedIn: 'root' })
export class PrismInterceptor implements HttpInterceptor {
  public readonly authStore = inject(AuthStore);

  public intercept(
    req: HttpRequest<any>,
    next: HttpHandler,
  ): Observable<HttpEvent<any>> {
    if (!navigator.onLine) {
      return EMPTY;
    }

    if (req.url.includes(FUSE_LOGOUT)) {
      document.cookie = '';
      if (isDevMode()) {
        location.href = '/errors/unauthorized-dev.html';
      } else {
        location.href = '/errors/unauthorized.html';
      }
    }

    const matchedReq = req.url?.match(PRISM_SERVICE_NAME_REGEX);

    if (!matchedReq?.length) {
      return next.handle(req);
    }

    const [matched] = matchedReq;
    const serviceName = matched.startsWith('/')
      ? matched.substring(1)
      : matched;
    const serviceUri = this.authStore
      .apiEndPoints()
      .filter((ep) => ep.key.includes(serviceName));

    if (serviceUri.length === 0) {
      return next.handle(req);
    }

    const url = req.url
      .replace(matched, serviceUri[0].value)
      .replace(/([^:]\/)\/+/g, '$1');
    const headers = req.headers
      .set(AUTH_HEADER, this.authStore.token())
      .set(CORRELATION_HEADER, UUID)
      .set(SOURCE_HEADER, 'Fuse');

    return next.handle(req.clone({ headers, url }));
  }
}
