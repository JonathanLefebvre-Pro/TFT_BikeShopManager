import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_EMPLOYEE } from '@/app/testing/test-fixtures';
import { EmployeeProfileSummary } from './employee-profile-summary';

describe('EmployeeProfileSummary', () => {
  let fixture: ComponentFixture<EmployeeProfileSummary>;
  let element: HTMLElement;

  async function render(employee = TEST_EMPLOYEE) {
    fixture.componentRef.setInput('employee', employee);
    await fixture.whenStable();
    element = fixture.nativeElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeProfileSummary],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeProfileSummary);
  });

  it('should display the initials, the role and the status badge', async () => {
    await render();
    const user = TEST_EMPLOYEE.user;
    const initials = `${user.firstName.charAt(0)}${user.lastName.charAt(0)}`.toUpperCase();

    expect(element.querySelector('.avatar')?.textContent?.trim()).toBe(initials);
    expect(element.querySelector('.badge.role')?.textContent?.trim()).toBe('Admin');
    expect(element.querySelector('[data-status="active"]')?.textContent?.trim()).toBe('Active');
  });

  it('should display "No end date" for a contract without end date', async () => {
    await render({ ...TEST_EMPLOYEE, contractEndAt: null });
    expect(element.querySelector('[data-status="permanent"]')?.textContent?.trim()).toBe(
      'No end date',
    );
  });

  it('should highlight a contract ending soon', async () => {
    const endAt = new Date();
    endAt.setDate(endAt.getDate() + 10);
    await render({ ...TEST_EMPLOYEE, contractEndAt: endAt });
    expect(element.querySelector('[data-status="ending-soon"]')).not.toBeNull();
  });

  it('should display an inactive employee', async () => {
    await render({ ...TEST_EMPLOYEE, isActive: false });
    expect(element.querySelector('.badges [data-status="inactive"]')?.textContent?.trim()).toBe(
      'Inactive',
    );
  });
});
