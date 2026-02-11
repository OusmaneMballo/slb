import { Injectable } from '@angular/core';
import { ToastLevel, ToastService } from '@sdo/web-components/toast';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  constructor(private toastService: ToastService) {}

  public showSuccessMessage(message: string, title?: string) {
    this.toastService.showMessage({
      level: ToastLevel.Success,
      message,
      title,
    });
  }

  public showErrorMessage(message: string, title?: string) {
    this.toastService.showMessage({
      level: ToastLevel.Danger,
      message,
      title,
    });
  }

  public showWarningMessage(message: string, title?: string) {
    this.toastService.showMessage({
      level: ToastLevel.Warning,
      message,
      title,
    });
  }
}
