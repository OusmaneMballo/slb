import {
  Component,
  Input,
  OnDestroy,
  OnInit,
  ViewEncapsulation,
} from "@angular/core";
import { Observable, Subscription, interval, switchMap, map } from "rxjs";

import { Column, TableConfig } from "@sdo/web-components/table";

import { ModbusBackendModel, ModbusStoreFacade } from "../../../core";
import { getTimeForDisplay } from "../../../shared/utils/common-util";

@Component({
  selector: "sdo-modbus-preview",
  templateUrl: "./preview.component.html",
  styleUrls: ["./preview.component.scss"],
  encapsulation: ViewEncapsulation.None,
})
export class PreviewComponent implements OnInit, OnDestroy {
  @Input() public deviceId: string;
  public channelData$: Observable<ModbusBackendModel.ModbusChannelData[]>;
  private subscription: Subscription;

  constructor(private modbusFacade: ModbusStoreFacade) {
    this.subscription = new Subscription();
  }
  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
  protected config: TableConfig = {
    editType: null,
    enableSelectionByCheckbox: false,
    reorderRowsByDrag: false,
  };
  public columns: Column[] = [
    {
      field: {
        type: "text",
        name: "channelName",
        label: "Measurement Point",
      },
      editable: false,
    },
    {
      field: {
        type: "text",
        name: "time",
        label: "Time",
      },
      editable: false,
    },
    {
      field: {
        type: "text",
        name: "value",
        label: "Raw value",
      },
      editable: false,
    },
    {
      field: {
        type: "text",
        name: "unit",
        label: "Unit",
      },
      editable: false,
    },
  ];

  ngOnInit(): void {
    this.channelData$ = this.modbusFacade.getChannelData().pipe(
      map((data: ModbusBackendModel.ModbusChannelData[]) =>
        data.map((item) => ({
          ...item,
          time: getTimeForDisplay(item.time),
          value: this.getValueForDisplay(item.value),
        })),
      ),
    );
    this.subscription.add(
      interval(1000)
        .pipe(
          switchMap(async () =>
            this.modbusFacade.getChannelDataRequest(this.deviceId),
          ),
        )
        .subscribe(),
    );
  }

  private getValueForDisplay(value: Number): number {
    return parseFloat(value.toPrecision(4));
  }
}
