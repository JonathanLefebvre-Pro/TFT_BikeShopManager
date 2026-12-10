import { TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { TEST_STOCK_ARTICLE } from '@/app/testing/test-fixtures';
import { StockArticleTableRow } from './stock-article-table-row';

// Action buttons of a row according to the role (same rule for every stock resource).
const buttonsFor = async (role: UserRoles) => {
  await TestBed.configureTestingModule({
    imports: [StockArticleTableRow],
    providers: [provideTestAuthRole(role)],
  }).compileComponents();
  const fixture = TestBed.createComponent(StockArticleTableRow);
  fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
  await fixture.whenStable();
  return [...(fixture.nativeElement.querySelectorAll('td.actionButtons button') as NodeListOf<HTMLButtonElement>)].map(
    (b) => b.className,
  );
};

describe('StockArticleTableRow : permissions', () => {
  it('Mechanic : read only, no action button', async () => {
    expect(await buttonsFor(UserRoles.Mechanic)).toEqual([]);
  });

  it('Seller (and Manager) : disable and edit, no delete', async () => {
    expect(await buttonsFor(UserRoles.Seller)).toEqual(['disable', 'edit']);
  });

  it('Admin : disable, edit and delete', async () => {
    expect(await buttonsFor(UserRoles.Admin)).toEqual(['disable', 'edit', 'delete']);
  });
});
