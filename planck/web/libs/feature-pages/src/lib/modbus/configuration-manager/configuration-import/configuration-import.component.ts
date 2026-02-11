import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  EventEmitter,
  OnDestroy,
  Output,
  ViewChild,
} from "@angular/core";
import {
  BehaviorSubject,
  EMPTY,
  fromEvent as observableFromEvent,
  Observable,
  of as observableOf,
  Subscription,
} from "rxjs";
import { catchError, filter, map } from "rxjs/operators";

import { ButtonType } from "@sdo/web-components/button";
import { SdoThemePalette } from "@sdo/web-components/core";
import { FileUploader } from "@sdo/web-components/file-upload";

@Component({
  selector: "sdo-configuration-import",
  templateUrl: "./configuration-import.component.html",
  styleUrls: ["./configuration-import.component.scss"],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ConfigurationImportComponent implements OnDestroy {
  protected readonly ButtonType = ButtonType;
  protected readonly SdoThemePalette = SdoThemePalette;

  public fileReaderSubscription: Subscription;

  /**
   * FileSelector reference
   */
  @ViewChild("fileSelector", { static: false })
  public fileSelector: ElementRef;

  /**
   * External file uploader
   */
  public uploader: FileUploader = new FileUploader({});

  /**
   * Has base drop zone over flag
   */
  public hasBaseDropZoneOver: boolean = false;

  /**
   * Import settings has error stream
   */
  public importSettingsError$: BehaviorSubject<string> = new BehaviorSubject(
    undefined,
  );

  /**
   * Emit event on import configurations
   */
  @Output() public importConfigurations: EventEmitter<any> = new EventEmitter();

  /**
   * ngOnDestroy
   */
  public ngOnDestroy(): void {
    if (this.fileReaderSubscription) {
      this.fileReaderSubscription.unsubscribe();
    }
  }

  /**
   * Run process imported file parsing when dropped file
   */
  public dropFile(fileList: FileList): void {
    this.processImportedFileParsing(fileList);
  }

  /**
   * Sets the hasBaseDropZoneOver flag to the desired value
   */
  public overDropZone(onOver: boolean): void {
    this.hasBaseDropZoneOver = onOver;
  }

  /**
   * Open file upload dialog
   */
  public onFileUpload(): void {
    this.fileSelector.nativeElement.value = "";
    this.fileSelector.nativeElement.click();
  }

  /**
   * Run process imported file parsing when file selected
   */
  public onFileSelect(event: Event): void {
    const fileList: FileList = (<HTMLInputElement>event.target).files;
    this.processImportedFileParsing(fileList);
  }

  private getFileType(file: File): string {
    const [fileTypeStr] = file.name.split(".").slice(-1);
    return fileTypeStr.toUpperCase();
  }

  private fileReader$(file: File): Observable<string> {
    const reader: FileReader = new FileReader();
    reader.readAsText(file);
    return observableFromEvent(reader, "load").pipe(
      map(() => <string>reader.result),
    );
  }

  public processImportedFileParsing(fileList: FileList): void {
    if (fileList.length > 0) {
      /* eslint-disable-next-line */
            const file: File = fileList[0];
      const fileType: string = this.getFileType(file);

      if (this.fileReaderSubscription) {
        this.fileReaderSubscription.unsubscribe();
      }

      this.fileReaderSubscription = this.fileReader$(file)
        .pipe(
          map((fileContent) => JSON.parse(fileContent)),
          map((fileContent) => {
            if (fileType !== "JSON") {
              this.importSettingsError$.next("Invalid File Type");
              return;
            }

            return fileContent;
          }),
          map((configurations) => this.validateConfigurations(configurations)),
          filter((validatedConfigurations) => !!validatedConfigurations),
          map((validatedConfigurations) =>
            this.onImportConfigurations(validatedConfigurations),
          ),
          catchError((error) => {
            this.importSettingsError$.next(error);
            return observableOf(EMPTY);
          }),
        )
        .subscribe();
    }
  }

  public validateConfigurations(configurations) {
    if (
      Object.prototype.hasOwnProperty.call(configurations, "title") &&
      Object.prototype.hasOwnProperty.call(configurations, "configuration") &&
      configurations.configuration.equipments?.length > 0
    ) {
      return configurations;
    } else {
      throw "Invalid configuration! Configuration must have title and equipments keys with at least one equipment";
    }
  }

  public onImportConfigurations(configurations: any): void {
    this.importConfigurations.emit(configurations);
  }
}
