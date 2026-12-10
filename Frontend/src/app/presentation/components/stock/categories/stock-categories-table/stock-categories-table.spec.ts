import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_CATEGORY } from '@/app/testing/test-fixtures';
import { StockCategoriesTable } from './stock-categories-table';

describe('StockCategoriesTable', () => {
  let component: StockCategoriesTable;
  let fixture: ComponentFixture<StockCategoriesTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockCategoriesTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockCategoriesTable);
    fixture.componentRef.setInput('categories', [TEST_STOCK_CATEGORY]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    fixture.componentRef.setInput('categoryPaths', new Map([[1, 'Components']]));
    fixture.componentRef.setInput('childrenCounts', new Map());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
