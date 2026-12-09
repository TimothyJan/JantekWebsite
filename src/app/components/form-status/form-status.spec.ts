import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FormStatus } from './form-status';

describe('FormStatus', () => {
  let component: FormStatus;
  let fixture: ComponentFixture<FormStatus>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormStatus],
    }).compileComponents();

    fixture = TestBed.createComponent(FormStatus);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
