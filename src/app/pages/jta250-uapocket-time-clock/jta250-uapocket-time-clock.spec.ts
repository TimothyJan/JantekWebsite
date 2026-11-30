import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Jta250UapocketTimeClock } from './jta250-uapocket-time-clock';

describe('Jta250UapocketTimeClock', () => {
  let component: Jta250UapocketTimeClock;
  let fixture: ComponentFixture<Jta250UapocketTimeClock>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Jta250UapocketTimeClock],
    }).compileComponents();

    fixture = TestBed.createComponent(Jta250UapocketTimeClock);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
