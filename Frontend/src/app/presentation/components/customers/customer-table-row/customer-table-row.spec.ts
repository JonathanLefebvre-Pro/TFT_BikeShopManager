import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { TEST_CUSTOMER } from '@/app/testing/test-fixtures';
import { CustomerTableRow } from './customer-table-row';

describe('CustomerTableRow', () => {
  let component: CustomerTableRow;
  let fixture: ComponentFixture<CustomerTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerTableRow);
    fixture.componentRef.setInput('customer', TEST_CUSTOMER);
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

  it('should display an "Active" badge for an active customer', () => {
    expect(statusBadge().dataset['status']).toBe('active');
    expect(statusBadge().textContent?.trim()).toBe('Active');
  });

  it('should display an "Inactive" badge for an inactive customer', async () => {
    fixture.componentRef.setInput('customer', { ...TEST_CUSTOMER, isActive: false });
    await fixture.whenStable();
    expect(statusBadge().dataset['status']).toBe('inactive');
    expect(statusBadge().textContent?.trim()).toBe('Inactive');
  });
});

describe('CustomerTableRow (role)', () => {
  const createRow = async (role: UserRoles) => {
    await TestBed.configureTestingModule({
      imports: [CustomerTableRow],
      providers: [provideTestAuthRole(role)],
    }).compileComponents();
    const fixture = TestBed.createComponent(CustomerTableRow);
    fixture.componentRef.setInput('customer', TEST_CUSTOMER);
    await fixture.whenStable();
    return Array.from(
      fixture.nativeElement.querySelectorAll('td.actionButtons button'),
    ) as HTMLButtonElement[];
  };

  it('Seller : action buttons enabled', async () => {
    expect((await createRow(UserRoles.Seller)).every((button) => !button.disabled)).toBe(true);
  });

  it('Mechanic : action buttons disabled with the reason', async () => {
    for (const button of await createRow(UserRoles.Mechanic)) {
      expect(button.disabled).toBe(true);
      expect(button.title).toContain('(Admin, Manager or Seller only)');
    }
  });
});
