import { CdkTableModule } from '@angular/cdk/table';
import { CommonModule } from '@angular/common';
import { Component, Signal, computed, inject, signal } from '@angular/core';
import { MatLegacyFormFieldModule as MatFormFieldModule } from '@angular/material/legacy-form-field';
import { MatLegacyInputModule as MatInputModule } from '@angular/material/legacy-input';
import { MatLegacyProgressSpinnerModule as MatProgressSpinnerModule } from '@angular/material/legacy-progress-spinner';
import { MatLegacySelectModule as MatSelectModule } from '@angular/material/legacy-select';
import {
  MatLegacyTableDataSource as MatTableDataSource,
  MatLegacyTableModule as MatTableModule,
} from '@angular/material/legacy-table';
import { ButtonModule } from '@sdo/web-components/button';
import {
  FileUploadModule,
  FileUploader,
} from '@sdo/web-components/file-upload';
import { IconModule } from '@sdo/web-components/icon';
import { ProgressBarModule } from '@sdo/web-components/progress-bar';

import { DownloadDirective } from 'src/app/core/directives/download.directive';
import { Attachment, pluginStatusMap } from 'src/app/core/models';
import {
  AttachmentStore,
  AuthStore,
  SinglePluginStore,
  UserPreferenceStore,
  UserInfoStore,
} from 'src/app/core/signal-stores';
import { displayFileSize } from 'src/app/utils';

import { DateFormatPipe } from '../../../pipes/date-format/date-format.pipe';

@Component({
  standalone: true,
  selector: 'sdo-supporting-files',
  templateUrl: './supporting-files.component.html',
  styleUrls: ['./supporting-files.component.scss'],
  imports: [
    CommonModule,
    IconModule,
    MatProgressSpinnerModule,
    ProgressBarModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ButtonModule,
    FileUploadModule,
    DownloadDirective,
    MatTableModule,
    CdkTableModule,
    DateFormatPipe,
  ],
})
export class SupportingFilesComponent {
  public readonly sps = inject(SinglePluginStore);
  public readonly as = inject(AuthStore);
  public readonly uis = inject(UserInfoStore);
  public readonly ups = inject(UserPreferenceStore);
  protected pluginStatusMap = signal(pluginStatusMap);
  public readonly attachmentStore = inject(AttachmentStore);

  protected columnsToDisplay: Array<string> = [
    'name',
    'dateAttached',
    'size',
    'download',
    'remove',
  ];

  protected tableDataSource: Signal<MatTableDataSource<Attachment>>;

  constructor() {
    this.tableDataSource = computed(() => {
      return new MatTableDataSource<Attachment>(
        this.attachmentStore.attachments(),
      );
    });
  }

  public fileUploader = new FileUploader({
    queueLimit: 5,
    maxFileSize: 1000000,
  });
  public hasDropZoneOver = false;

  protected overDropZone(onOver: boolean): void {
    this.hasDropZoneOver = onOver;
  }

  public removeFile(attachment: Attachment) {
    this.attachmentStore.delete(attachment.id);
  }

  public uploadFile(fileList: FileList) {
    if (this.attachmentStore.attachments().length >= 5) return;

    const formData = new FormData();
    for (let i = 0; i < fileList.length; i++) {
      formData.append('files', fileList.item(i), fileList.item(i).name);
    }

    this.attachmentStore.upload({
      parentId: this.sps.plugin().id,
      formData,
    });
  }

  public downloadFile(id: string) {
    this.attachmentStore.download(id);
  }

  public formatFileSize(length: number) {
    return displayFileSize(length);
  }

  public getIconName(fileName: string) {
    let fileType = '';

    const dotIndex = fileName.lastIndexOf('.');

    if (dotIndex > 0) {
      fileType = fileName.substring(dotIndex + 1, fileName.length);
    }

    switch (fileType) {
      case 'xls':
      case 'xlsx':
        return 'xls-file';
      case 'doc':
      case 'docx':
        return 'doc-file';
      case 'txt':
        return 'txt-file';
      case 'pdf':
        return 'pdf-file';
      case 'csv':
        return 'csv-file';
      case 'png':
      case 'jpeg':
      case 'jpg':
        return 'image';
      default:
        return 'document';
    }
  }

  public isVisible(): boolean {
    if (this.attachmentStore.loading() || this.attachmentStore.uploading())
      return true;
    if (
      this.pluginStatusMap().Accepted ===
      this.pluginStatusMap()[this.sps.plugin()?.status]
    )
      return true;

    return false;
  }
}
