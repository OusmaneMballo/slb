import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Approval,
  AddApproval,
  Build,
  PluginPack,
  PluginPackCreateBuild,
  RevokeApproval,
} from '../models';
import { FUSE_URL } from './constants';

@Injectable({ providedIn: 'root' })
export class PluginPackService {
  constructor(private http: HttpClient) {}

  public getPluginPacks(): Observable<PluginPack[]> {
    return this.http.get<PluginPack[]>(`${FUSE_URL}/pluginPacks/`);
  }

  public getPluginPackById(id: string): Observable<PluginPack> {
    return this.http.get<PluginPack>(`${FUSE_URL}/pluginPack/${id}`);
  }

  public create(pack: PluginPack): Observable<PluginPack> {
    return this.http.post<PluginPack>(`${FUSE_URL}/pluginPack/`, pack);
  }

  public update(pack: Partial<PluginPack>): Observable<PluginPack> {
    return this.http.put<PluginPack>(`${FUSE_URL}/pluginPack/${pack.id}`, pack);
  }

  public delete(id: string): Observable<void> {
    return this.http.delete<void>(`${FUSE_URL}/plugin/${id}`);
  }

  public submitForReview(packId: string): Observable<PluginPack> {
    return this.http.put<PluginPack>(`${FUSE_URL}/plugin/${packId}/submit`, {});
  }

  public resetApprovalToNew(packId: string): Observable<PluginPack> {
    return this.http.put<PluginPack>(`${FUSE_URL}/plugin/${packId}/reset`, {});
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

  public createBuild(createBuild: PluginPackCreateBuild): Observable<Build> {
    const request = {
      version: createBuild.version,
      shortDescription: createBuild.shortDescription,
      fullDescription: createBuild.fullDescription,
      tags: [...createBuild.tags],
    };

    return this.http.post<Build>(
      `${FUSE_URL}/pluginPack/${createBuild.packId}/build`,
      request,
    );
  }
}
