import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthToken, Context } from '../models/auth.model';
import { CONTEXT_URL, LOGOUT_URL, TOKEN_URL } from './constants';
import { getCorrelationHeaders, getRetryRequest } from './util';

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private httpClient: HttpClient) {}

  public getToken(): Observable<AuthToken> {
    return this.httpClient
      .post<AuthToken>(TOKEN_URL, getCorrelationHeaders())
      .pipe(getRetryRequest<AuthToken>());
  }

  public getContext(): Observable<Context> {
    return this.httpClient
      .get<Context>(CONTEXT_URL, getCorrelationHeaders())
      .pipe(getRetryRequest<Context>());
  }

  public logout(): Observable<any> {
    return this.httpClient.post(LOGOUT_URL, getCorrelationHeaders());
  }
}
