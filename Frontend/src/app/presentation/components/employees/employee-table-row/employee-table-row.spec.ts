import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { TEST_EMPLOYEE } from '@/app/testing/test-fixtures';
import { EmployeeTableRow } from './employee-table-row';

describe('EmployeeTableRow', () => {
  let component: EmployeeTableRow;
  let fixture: ComponentFixture<EmployeeTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeTableRow);

    fixture.componentRef.setInput('employee', TEST_EMPLOYEE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  const buttons = () =>
    Array.from(fixture.nativeElement.querySelectorAll('td.actionButtons button')) as HTMLButtonElement[];

  it('should enable the action buttons when the role allows them', () => {
    expect(buttons().every((button) => !button.disabled)).toBe(true);
  });

  const statusBadge = () => fixture.nativeElement.querySelector('td .status') as HTMLElement;

  it('should display an "Active" badge for an active employee', () => {
    expect(statusBadge().dataset['status']).toBe('active');
    expect(statusBadge().textContent?.trim()).toBe('Active');
  });

  it('should display an "Inactive" badge for an inactive employee', async () => {
    fixture.componentRef.setInput('employee', { ...TEST_EMPLOYEE, isActive: false });
    await fixture.whenStable();
    expect(statusBadge().dataset['status']).toBe('inactive');
    expect(statusBadge().textContent?.trim()).toBe('Inactive');
  });
});

describe('EmployeeTableRow (role)', () => {
  const createRow = async (role: UserRoles) => {
    await TestBed.configureTestingModule({
      imports: [EmployeeTableRow],
      providers: [provideTestAuthRole(role)],
    }).compileComponents();
    const fixture = TestBed.createComponent(EmployeeTableRow);
    fixture.componentRef.setInput('employee', TEST_EMPLOYEE);
    await fixture.whenStable();
    return Array.from(
      fixture.nativeElement.querySelectorAll('td.actionButtons button'),
    ) as HTMLButtonElement[];
  };

  it('Manager : action buttons enabled', async () => {
    expect((await createRow(UserRoles.Manager)).every((button) => !button.disabled)).toBe(true);
  });

  it('Seller : action buttons disabled with the reason', async () => {
    for (const button of await createRow(UserRoles.Seller)) {
      expect(button.disabled).toBe(true);
      expect(button.title).toContain('(Admin or Manager only)');
    }
  });
});
