import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { FUSE_URL } from './constants';
import { AuditLogEntry } from '../models';

@Injectable({ providedIn: 'root' })
export class AuditLogsService {
  constructor(private http: HttpClient) {}

  public getLogs(id: string): Observable<AuditLogEntry[]> {
    return this.http.get<AuditLogEntry[]>(`${FUSE_URL}/auditlogs/${id}`);
  }
}
