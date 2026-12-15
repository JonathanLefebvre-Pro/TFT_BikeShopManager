import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DatePipe } from '@angular/common';
import { TEST_EMPLOYEE } from '@/app/testing/test-fixtures';
import { EmployeeEditPanel } from './employee-edit-panel';

describe('EmployeeEditPanel', () => {
  let component: EmployeeEditPanel;
  let fixture: ComponentFixture<EmployeeEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeEditPanel],
      providers: [DatePipe],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeEditPanel);

    fixture.componentRef.setInput('employee', TEST_EMPLOYEE);

    fixture.componentRef.setInput('roleSelectOptions', []);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
