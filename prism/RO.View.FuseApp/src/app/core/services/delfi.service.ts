import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { DELFI_SERVICE } from './constants';
import { getRetryRequest } from './util';
import { Association, DelfiUser } from '../models';

const DEPARTMENT_NAMES = ['Department-Shared', 'DrillOps Fuse'];
const BILLING_ACCOUNTS = ['DrillPlanShared', 'SLB-B500'];

@Injectable({ providedIn: 'root' })
export class DelfiService {
  constructor(private httpClient: HttpClient) {}

  public getUserAssociations(): Observable<Association[]> {
    return this.httpClient
      .post<Association[]>(
        `${DELFI_SERVICE}/userassociation/accountAssociations`,
        '{}',
      )
      .pipe(getRetryRequest<Association[]>())
      .pipe(
        map((data: Association[]) =>
          data.filter(
            (d) =>
              d.departmentAssociations.filter((da) =>
                DEPARTMENT_NAMES.includes(da.name),
              ).length > 0 && BILLING_ACCOUNTS.includes(d.billingAccountId),
          ),
        ),
      );
  }

  public getUsersByDepartment(departmentId: string): Observable<DelfiUser[]> {
    return this.httpClient
      .get<
        DelfiUser[]
      >(`${DELFI_SERVICE}/accounts/${BILLING_ACCOUNTS[0]}/departments/${departmentId}/users`)
      .pipe(getRetryRequest<DelfiUser[]>());
  }
}
