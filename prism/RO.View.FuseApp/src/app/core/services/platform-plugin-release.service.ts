import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { PlatformPluginRelease } from '../models/platform-plugin-release';
import { FUSE_URL } from './constants';

@Injectable({ providedIn: 'root' })
export class PlatformPluginReleaseService {
  constructor(private http: HttpClient) {}

  public getPlatformPluginReleaseById(
    id: string,
  ): Observable<PlatformPluginRelease> {
    return this.http.get<PlatformPluginRelease>(
      `${FUSE_URL}/releases/by-platform/${id}`,
    );
  }
}
