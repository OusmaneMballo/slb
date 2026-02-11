import { Component, OnInit } from "@angular/core";
import { Observable } from "rxjs";
import { publishReplay, refCount } from "rxjs/operators";

import { CoreService, ModbusStoreFacade } from "../core/index";

/**
 * Class to represent Data Source Component
 */
@Component({
  selector: "sdo-modbus",
  templateUrl: "./modbus.component.html",
  styleUrls: ["./modbus.component.scss"],
})
export class ModbusComponent implements OnInit {
  /**
   * If well is active stream
   */
  public isWellActive$: Observable<boolean>;

  private coreService: CoreService;

  constructor(
    coreService: CoreService,
    private modbusFacade: ModbusStoreFacade,
  ) {
    this.coreService = coreService;
    this.modbusFacade.getAllDevices();
  }

  public ngOnInit(): void {
    this.isWellActive$ = this.coreService.isWellActive$.pipe(
      publishReplay(1),
      refCount(),
    );
  }
}
