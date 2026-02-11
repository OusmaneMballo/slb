import {
  Directive,
  ElementRef,
  HostBinding,
  HostListener,
  Input,
  OnDestroy,
  inject,
} from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { Attachment } from '../models/attachment.model';
import { AttachmentService } from '../services/attachment.service';

@Directive({
  standalone: true,
  selector: '[download]',
  exportAs: 'download',
})
export class DownloadDirective implements OnDestroy {
  public readonly as = inject(AttachmentService);
  public readonly ref = inject(ElementRef);
  @Input()
  public attachment: Attachment;

  private destroy$: Subject<void> = new Subject<void>();

  public _loading = false;

  @HostListener('click')
  public onClick(): void {
    if (this._loading) return;

    this._loading = true;
    this.as
      .download(this.attachment.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe((fileBlob: Blob) => {
        this.ref.nativeElement.href = window.URL.createObjectURL(fileBlob);
        this.ref.nativeElement.download = this.attachment.name;
        this.ref.nativeElement.click();
        this._loading = false;
      });
  }

  // your loading custom class
  @HostBinding('class.btn-loading') public get loading() {
    return this._loading;
  }

  public ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
