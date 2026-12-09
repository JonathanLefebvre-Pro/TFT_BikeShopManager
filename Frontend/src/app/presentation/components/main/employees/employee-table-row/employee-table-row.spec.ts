import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_EMPLOYEE } from '@/app/testing/test-fixtures';
import { EmployeeTableRow } from './employee-table-row';

describe('EmployeeTableRow', () => {
  let component: EmployeeTableRow;
  let fixture: ComponentFixture<EmployeeTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeTableRow],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeTableRow);

    fixture.componentRef.setInput('employee', TEST_EMPLOYEE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
