import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_ARTICLE } from '@/app/testing/test-fixtures';
import { StockArticleTableRow } from './stock-article-table-row';

describe('StockArticleTableRow', () => {
  let component: StockArticleTableRow;
  let fixture: ComponentFixture<StockArticleTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticleTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin)],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticleTableRow);
    fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  // td : Name, Brand, Category, [Purchase, VAT], Price, Stock... (purchase columns shown by default)
  const stockCell = () => fixture.nativeElement.querySelectorAll('td')[6] as HTMLElement;
  const purchaseCells = () => fixture.nativeElement.querySelectorAll('td.purchase') as NodeListOf<HTMLElement>;

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display the purchase price and the VAT rate by default', () => {
    expect(purchaseCells().length).toBe(2);
    expect(purchaseCells()[0].textContent).toContain('€4.50');
  });

  it('should hide the purchase price and the VAT rate', async () => {
    fixture.componentRef.setInput('showPurchasePrices', false);
    await fixture.whenStable();
    expect(purchaseCells().length).toBe(0);
  });

  it('should not flag a stock above the minimum quantity', () => {
    expect(stockCell().classList).not.toContain('low-stock');
  });

  it('should flag a stock at or below the minimum quantity', async () => {
    fixture.componentRef.setInput('article', { ...TEST_STOCK_ARTICLE, availableQuantity: 5, minQuantity: 5 });
    await fixture.whenStable();
    expect(stockCell().classList).toContain('low-stock');
  });
});
