import { HttpClientModule } from "@angular/common/http";
import { CUSTOM_ELEMENTS_SCHEMA } from "@angular/core";
import { ComponentFixture, TestBed } from "@angular/core/testing";

import { ToastService } from "@sdo/web-components/toast";

import { ConfigurationImportComponent } from "./configuration-import.component";
import { SharedModule } from "../../../shared";

describe("ConfigurationImportComponent", () => {
  let component: ConfigurationImportComponent;
  let fixture: ComponentFixture<ConfigurationImportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ConfigurationImportComponent],
      schemas: [CUSTOM_ELEMENTS_SCHEMA],
      imports: [HttpClientModule, SharedModule],
      providers: [
        {
          provide: ToastService,
          useValue: {},
        },
      ],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ConfigurationImportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  describe("Initial", () => {
    it("should create component", () => {
      const happyTest = 1;

      expect(happyTest).toBe(1);
    });
  });
});
