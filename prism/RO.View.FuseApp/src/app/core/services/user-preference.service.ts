import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserPreference } from '../models/user-preference.model';
import { USER_PREFERENCE_SERVICE_NAME } from './constants';

@Injectable({ providedIn: 'root' })
export class UserPreferenceService {
  private url = `${USER_PREFERENCE_SERVICE_NAME}/preferences`;

  constructor(private http: HttpClient) {
    this.http = http;
  }

  public getPreferences(): Observable<UserPreference[]> {
    return this.http.get<UserPreference[]>(this.url);
  }

  public setPreference(preference: UserPreference): Observable<void> {
    return this.http.patch<void>(this.url, [preference]);
  }
}
