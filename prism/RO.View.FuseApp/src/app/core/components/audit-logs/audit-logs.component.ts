import { CommonModule } from '@angular/common';
import {
  Input,
  Component,
  OnChanges,
  SimpleChanges,
  ViewChild,
  ChangeDetectorRef,
} from '@angular/core';
import { CdkTableModule } from '@angular/cdk/table';
import {
  MatLegacyTableModule as MatTableModule,
  MatLegacyTableDataSource as MatTableDataSource,
} from '@angular/material/legacy-table';
import { MatSort, MatSortModule } from '@angular/material/sort';

import { DateFormatPipe } from '../../../pipes/date-format/date-format.pipe';

import { AuditLogEntry } from '../../models';

@Component({
  standalone: true,
  selector: 'sdo-audit-logs',
  templateUrl: './audit-logs.component.html',
  styleUrls: ['./audit-logs.component.scss'],
  imports: [
    CdkTableModule,
    CommonModule,
    DateFormatPipe,
    MatTableModule,
    MatSortModule,
  ],
})
export class AuditLogsComponent implements OnChanges {
  @Input()
  public auditLogs: AuditLogEntry[];

  protected columnsToDisplay: Array<string> = ['date', 'user', 'message'];

  protected tableDataSource: MatTableDataSource<AuditLogEntry>;

  @ViewChild('sort', { static: true })
  private sort: MatSort;

  constructor(private changeDetectorRef: ChangeDetectorRef) {
    this.tableDataSource = new MatTableDataSource<AuditLogEntry>(
      this.auditLogs,
    );
    this.tableDataSource.sortingDataAccessor = (item, property) => {
      switch (property) {
        case 'user':
          return item.user?.displayName || '';
        default:
          return item[property];
      }
    };

    this.tableDataSource.sort = this.sort;
  }

  public ngOnChanges(changes: SimpleChanges): void {
    if (changes.auditLogs) {
      this.tableDataSource.data = changes.auditLogs.currentValue;
      this.tableDataSource.sort = this.sort;
      this.changeDetectorRef.detectChanges();
    }
  }
}
