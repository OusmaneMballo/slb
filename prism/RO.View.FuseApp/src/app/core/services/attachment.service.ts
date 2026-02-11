import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import { Attachment, Upload } from '../models/attachment.model';
import { FUSE_URL } from './constants';

@Injectable({ providedIn: 'root' })
export class AttachmentService {
  constructor(
    private http: HttpClient,
    private route: ActivatedRoute,
  ) {}

  public getAttachments(parentId: string): Observable<Attachment[]> {
    return this.http.get<Attachment[]>(`${FUSE_URL}/attachments/${parentId}`);
  }

  public getAttachmentById(id: string): Observable<Attachment> {
    return this.http.get<Attachment>(`${FUSE_URL}/attachment/${id}`);
  }

  public upload(uploadData: Upload): Observable<Attachment[]> {
    return this.http.post<Attachment[]>(
      `${FUSE_URL}/attachment/${uploadData.parentId}`,
      uploadData.formData,
    );
  }

  public download(id: string): Observable<Blob> {
    return this.http.get(`${FUSE_URL}/attachment/${id}/download`, {
      responseType: 'blob',
    });
  }

  public delete(id: string): Observable<void> {
    return this.http.delete<void>(`${FUSE_URL}/attachment/${id}`);
  }
}
