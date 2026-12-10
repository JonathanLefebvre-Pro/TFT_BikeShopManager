import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_EMPLOYEE } from '@/app/testing/test-fixtures';
import { EmployeeProfileEditPanel } from './employee-profile-edit-panel';

describe('EmployeeProfileEditPanel', () => {
  let component: EmployeeProfileEditPanel;
  let fixture: ComponentFixture<EmployeeProfileEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeProfileEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeProfileEditPanel);

    fixture.componentRef.setInput('employee', TEST_EMPLOYEE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
