import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashBoardDetails } from './dash-board-details';

describe('DashBoardDetails', () => {
  let component: DashBoardDetails;
  let fixture: ComponentFixture<DashBoardDetails>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashBoardDetails],
    }).compileComponents();

    fixture = TestBed.createComponent(DashBoardDetails);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
