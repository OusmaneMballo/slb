import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StatusLightCardComponent } from './status-light-card.component';

describe('StatusLightCardComponent', () => {
  let component: StatusLightCardComponent;
  let fixture: ComponentFixture<StatusLightCardComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [StatusLightCardComponent],
    });
    fixture = TestBed.createComponent(StatusLightCardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
