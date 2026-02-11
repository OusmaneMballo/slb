import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { User } from '../models/user.model';
import { FUSE_URL } from './constants';
import { getRetryRequest } from './util';
import { RequestAccess } from '../models/request-access.model';

@Injectable({ providedIn: 'root' })
export class UserInfoService {
  constructor(private http: HttpClient) {}

  public getUserInfo(): Observable<User> {
    return this.http
      .get<User>(`${FUSE_URL}/users/current`)
      .pipe(getRetryRequest<User>());
  }

  public getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${FUSE_URL}/users`);
  }

  public addUser(user: User): Observable<User> {
    return this.http.post<User>(`${FUSE_URL}/users`, user);
  }

  public removeUser(email: string): Observable<any> {
    return this.http.delete<any>(`${FUSE_URL}/users/${email}`);
  }

  public updateUser(user: User): Observable<User> {
    return this.http.put<User>(`${FUSE_URL}/users`, user);
  }

  public sendRequestAccess(requestAccess: RequestAccess): Observable<any> {
    return this.http.post<RequestAccess>(
      `${FUSE_URL}/users/requestAccess`,
      requestAccess,
    );
  }
}
