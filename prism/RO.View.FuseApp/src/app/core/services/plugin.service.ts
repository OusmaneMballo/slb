import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import {
  AddApproval,
  Approval,
  RevokeApproval,
} from '../models/approval.model';
import { Plugin } from '../models/plugin.model';
import { FUSE_URL } from './constants';
import { PendingBuild, TeamMember, NotificationSubscription } from '../models';

@Injectable({ providedIn: 'root' })
export class PluginService {
  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
  ) {}

  public getPlugins(): Observable<Plugin[]> {
    return this.http.get<Plugin[]>(`${FUSE_URL}/plugins/`);
  }

  public getPluginById(id: string): Observable<Plugin> {
    return this.http.get<Plugin>(`${FUSE_URL}/plugin/${id}`);
  }

  public create(plugin: Plugin): Observable<Plugin> {
    return this.http.post<Plugin>(`${FUSE_URL}/plugin/`, plugin);
  }

  public delete(id: string): Observable<void> {
    return this.http.delete<void>(`${FUSE_URL}/plugin/${id}`);
  }

  public update(plugin: Partial<Plugin>): Observable<Plugin> {
    return this.http.put<Plugin>(`${FUSE_URL}/plugin/${plugin.id}`, plugin);
  }

  public submitForReview(pluginId: string): Observable<Plugin> {
    return this.http.put<Plugin>(`${FUSE_URL}/plugin/${pluginId}/submit`, {});
  }

  public resetApprovalToNew(pluginId: string): Observable<Plugin> {
    return this.http.put<Plugin>(`${FUSE_URL}/plugin/${pluginId}/reset`, {});
  }

  public addApproval(addApproval: AddApproval): Observable<Approval> {
    return this.http.post<Approval>(
      `${FUSE_URL}/plugin/${addApproval.id}/approval`,
      addApproval.approvalDetail,
    );
  }

  public revokeApproval(revokeApproval: RevokeApproval): Observable<void> {
    return this.http.delete<void>(
      `${FUSE_URL}/plugin/${revokeApproval.id}/approval/${revokeApproval.approvalId}`,
    );
  }

  public addTeamMember(
    pluginId: string,
    member: TeamMember,
  ): Observable<TeamMember[]> {
    return this.http.post<TeamMember[]>(
      `${FUSE_URL}/team/${pluginId}/member`,
      member,
    );
  }

  public removeTeamMember(
    pluginId: string,
    memberId: string,
  ): Observable<TeamMember[]> {
    return this.http.delete<TeamMember[]>(
      `${FUSE_URL}/team/${pluginId}/member/${memberId}`,
    );
  }

  public subscribeOrUnsubscribeNotification(
    subscription: NotificationSubscription,
  ): Observable<TeamMember[]> {
    return this.http.put<TeamMember[]>(
      `${FUSE_URL}/team/${subscription.pluginId}/notifications`,
      subscription,
    );
  }

  public getBuildsRequiringAttention(role: string): Observable<PendingBuild[]> {
    return this.http.get<PendingBuild[]>(
      `${FUSE_URL}/builds/${role}/awaiting-approval`,
    );
  }
}
