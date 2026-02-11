import { CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";
import { of } from "rxjs";

import { PreviewComponent } from "./preview.component";
import { ModbusStoreFacade } from "../../../core";

describe("PreviewComponent", () => {
  let component: PreviewComponent;
  let fixture: ComponentFixture<PreviewComponent>;
  let modbusFacadeMock: any;

  beforeEach(async () => {
    modbusFacadeMock = {
      getChannelData: jest.fn(),
      getChannelDataRequest: jest.fn(),
    };
    modbusFacadeMock.getChannelData.mockImplementation(() => {
      return of([]);
    });
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PreviewComponent],
      providers: [
        {
          provide: ModbusStoreFacade,
          useValue: modbusFacadeMock,
        },
      ],
      schemas: [CUSTOM_ELEMENTS_SCHEMA, NO_ERRORS_SCHEMA],
    });
    fixture = TestBed.createComponent(PreviewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });

  it("should call getChannelData on init", () => {
    expect(modbusFacadeMock.getChannelData).toHaveBeenCalled();
  });

  it("should call getChannelDataRequest every second", (done) => {
    setTimeout(() => {
      expect(modbusFacadeMock.getChannelDataRequest).toHaveBeenCalled();
      done();
    }, 1000);
  });
});
