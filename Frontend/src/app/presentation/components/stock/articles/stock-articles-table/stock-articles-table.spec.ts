import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_ARTICLE } from '@/app/testing/test-fixtures';
import { StockArticlesTable } from './stock-articles-table';

describe('StockArticlesTable', () => {
  let component: StockArticlesTable;
  let fixture: ComponentFixture<StockArticlesTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticlesTable],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticlesTable);
    fixture.componentRef.setInput('articles', [TEST_STOCK_ARTICLE]);
    fixture.componentRef.setInput('currentPageNumber', 1);
    fixture.componentRef.setInput('maxPagesNumber', 1);
    fixture.componentRef.setInput('brandNames', new Map());
    fixture.componentRef.setInput('categoryPaths', new Map());
    fixture.componentRef.setInput('vatRates', new Map());
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
