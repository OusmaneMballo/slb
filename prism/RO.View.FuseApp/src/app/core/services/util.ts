import { retry, timer } from 'rxjs';
import { OFFLINE } from '../signal-stores/auth/constants';
import { HttpHeaders } from '@angular/common/http';

export const UUID = `Fuse:${Date.now().toString()}`;

export function getRetryRequest<T>() {
  return retry<T>({
    count: 5,
    delay: (err, retryCount) => {
      if (!navigator.onLine) {
        throw new Error(OFFLINE);
      }

      if (err?.status === 401 || err?.status === 500) {
        throw err;
      }

      return timer(retryCount * 5 * 1000);
    },
  });
}

export function getCorrelationHeaders() {
  const headers = new HttpHeaders();
  return { headers: headers.set('x-correlation-id', UUID) };
}
