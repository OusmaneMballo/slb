import { CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { of } from "rxjs";
import { v4 as uuidv4 } from "uuid";

import { SdoCommonDialogService } from "@sdo/web-components/core";

import { ChannelListComponent } from "./channel-list.component";
import { ModbusBackendModel, ModbusStoreFacade } from "../../../core";

jest.mock("uuid", () => ({
  v4: () => "123e4567-e89b-12d3-a456-42661417400",
}));

describe("ChannelListComponent", () => {
  let component: ChannelListComponent;
  let fixture: ComponentFixture<ChannelListComponent>;
  let modbusFacadeMock: any;

  const equipment: ModbusBackendModel.ModbusEquipment = {
    internalId: `${uuidv4()}0`,
    name: "Equipment-1",
    serverId: "1",
    pollRate: "1000",
    functionCode: ModbusBackendModel.FunctionCode.Holding,
    channels: [
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 1,
        channelName: "Channel_1",
        unit: "degC",
      },
      {
        dataType: ModbusBackendModel.DataType.Int16SB,
        address: 2,
        channelName: "Channel_2",
        unit: "Pa",
      },
    ],
  };

  beforeEach(() => {
    modbusFacadeMock = {
      setSelectedEquipment: jest.fn(),
      getSelectedEquipment: jest.fn(),
      getBusyChannels: jest.fn(),
    };
    modbusFacadeMock.getBusyChannels.mockImplementation(() => {
      return of([]);
    });
    modbusFacadeMock.getSelectedEquipment.mockImplementation(() => {
      return of(equipment);
    });
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [ChannelListComponent],
      providers: [
        {
          provide: ModbusStoreFacade,
          useValue: modbusFacadeMock,
        },
        {
          provide: SdoCommonDialogService,
          useValue: {
            openConfirmationDialog: () => undefined,
          },
        },
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA],
    });
    fixture = TestBed.createComponent(ChannelListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
