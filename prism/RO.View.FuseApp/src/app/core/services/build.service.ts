import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import { Build } from '../models/build.model';
import { BuildStatus } from '../models/status.model';
import { FUSE_URL } from './constants';
import {
  AddApproval,
  Approval,
  RevokeApproval,
} from '../models/approval.model';

@Injectable({ providedIn: 'root' })
export class BuildService {
  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
  ) {}

  public getBuilds(): Observable<Build[]> {
    return this.http.get<Build[]>(`${FUSE_URL}/builds/`);
  }

  public getBuildsByPluginId(pluginId: string): Observable<Build[]> {
    return this.http.get<Build[]>(`${FUSE_URL}/builds/${pluginId}`);
  }

  public getBuildById(id: string): Observable<Build> {
    return this.http.get<Build>(`${FUSE_URL}/build/${id}`);
  }

  public update(build: Partial<Build>): Observable<Build> {
    return this.http.put<Build>(`${FUSE_URL}/build/${build.id}`, build);
  }

  public getBuildsByStatus(
    pluginId: string,
    buildStatus: BuildStatus,
  ): Observable<Build[]> {
    return this.http.get<Build[]>(
      `${FUSE_URL}/builds/${pluginId}/${buildStatus}`,
    );
  }

  public updateManyBuildsStatus(
    buildIds: string[],
    buildStatus: BuildStatus,
  ): Observable<Build[]> {
    return this.http.put<Build[]>(
      `${FUSE_URL}/builds/${buildStatus}`,
      buildIds,
    );
  }

  public archiveRestoreBuilds(
    ids: string[],
    isArchived: boolean,
  ): Observable<Build[]> {
    return this.http.put<Build[]>(`${FUSE_URL}/builds/archive-restore`, {
      ids,
      isArchived,
    });
  }

  public submitBuildForReview(buildId: string): Observable<Build> {
    return this.http.put<Build>(`${FUSE_URL}/build/${buildId}/submit`, {});
  }

  public submitBuildForStore(buildId: string): Observable<Build> {
    return this.http.put<Build>(`${FUSE_URL}/build/${buildId}/production`, {});
  }

  public addApproval(addApproval: AddApproval): Observable<Approval> {
    return this.http.post<Approval>(
      `${FUSE_URL}/build/${addApproval.id}/approval`,
      addApproval.approvalDetail,
    );
  }

  public revokeApproval(revokeApproval: RevokeApproval): Observable<void> {
    return this.http.delete<void>(
      `${FUSE_URL}/build/${revokeApproval.id}/approval/${revokeApproval.approvalId}`,
    );
  }

  public updateStatusToArchive(buildId: string): Observable<Build> {
    return this.http.put<Build>(`${FUSE_URL}/build/${buildId}/archive`, {});
  }

  public updateStatusToNew(buildId: string): Observable<Build> {
    return this.http.put<Build>(`${FUSE_URL}/build/${buildId}/new`, {});
  }

  public hideOrRestorManyBuilds(
    buildIds: string[],
    isHidden: boolean,
  ): Observable<Build[]> {
    return this.http.put<Build[]>(`${FUSE_URL}/builds/hide-from-store`, {
      buildsId: buildIds,
      isHidden,
    });
  }
}
