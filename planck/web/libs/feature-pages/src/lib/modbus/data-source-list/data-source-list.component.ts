import { Component, EventEmitter, Input, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { Observable } from "rxjs";

import { CardState } from "@sdo/web-components/card";

import { ModbusBackendModel, ModbusStoreFacade } from "../../core";
import { Device, DeviceState } from "../../core/models/modbus";
import { getTileLabel, getTileState } from "../../shared/utils/card-helper";

@Component({
  selector: "sdo-data-source-list",
  templateUrl: "./data-source-list.component.html",
  styleUrls: ["./data-source-list.component.scss"],
})
export class DataSourceListComponent implements OnInit {
  public onSetupClickedBF: EventEmitter<string> = new EventEmitter<string>();

  /**
   * Observable of array with data for source row
   */
  public list$: Observable<Array<ModbusBackendModel.Device>>;

  /**
   * ID of selected device
   */
  public deviceId: string;

  @Input()
  public showLoader: boolean;

  constructor(
    private modbusFacade: ModbusStoreFacade,
    private router: Router,
    private activatedRoute: ActivatedRoute,
  ) {}
  public ngOnInit(): void {
    this.list$ = this.modbusFacade.getDevices();
  }

  /**
   * Emit event with item id after click on setup button
   */
  public onSetupClick(event: Device): void {
    this.router.navigate(["../settings", event.id], {
      relativeTo: this.activatedRoute,
    });
  }

  public getTileLabel(deviceState: DeviceState): string {
    return getTileLabel(deviceState);
  }

  public getTileState(deviceState: DeviceState): CardState {
    return getTileState(deviceState);
  }
}
