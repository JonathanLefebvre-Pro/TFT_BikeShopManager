import { TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { TEST_STOCK_ARTICLE } from '@/app/testing/test-fixtures';
import { StockArticleTableRow } from './stock-article-table-row';

const WRITE_DENIED = 'Your role is not allowed to do this action (Admin, Manager or Seller only)';
const DELETE_DENIED = 'Your role is not allowed to do this action (Admin only)';

// Action buttons of a row according to the role (same rule for every stock resource) :
// always displayed, disabled with the reason as tooltip when the role does not allow the action.
const buttonsFor = async (role: UserRoles) => {
  await TestBed.configureTestingModule({
    imports: [StockArticleTableRow],
    providers: [provideTestAuthRole(role)],
  }).compileComponents();
  const fixture = TestBed.createComponent(StockArticleTableRow);
  fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
  await fixture.whenStable();
  const buttons = fixture.nativeElement.querySelectorAll('td.actionButtons button') as NodeListOf<HTMLButtonElement>;
  return [...buttons].map((b) => ({ name: b.className, disabled: b.disabled, title: b.title }));
};

describe('StockArticleTableRow : permissions', () => {
  it('Mechanic : every action disabled with the reason', async () => {
    expect(await buttonsFor(UserRoles.Mechanic)).toEqual([
      { name: 'disable', disabled: true, title: WRITE_DENIED },
      { name: 'edit', disabled: true, title: WRITE_DENIED },
      { name: 'delete', disabled: true, title: DELETE_DENIED },
    ]);
  });

  it('Seller (and Manager) : disable and edit allowed, delete disabled with the reason', async () => {
    expect(await buttonsFor(UserRoles.Seller)).toEqual([
      { name: 'disable', disabled: false, title: 'Disable' },
      { name: 'edit', disabled: false, title: 'Edit' },
      { name: 'delete', disabled: true, title: DELETE_DENIED },
    ]);
  });

  it('Admin : every action allowed', async () => {
    expect(await buttonsFor(UserRoles.Admin)).toEqual([
      { name: 'disable', disabled: false, title: 'Disable' },
      { name: 'edit', disabled: false, title: 'Edit' },
      { name: 'delete', disabled: false, title: 'Delete' },
    ]);
  });
});
