import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TEST_STOCK_ARTICLE, TEST_STOCK_IMAGE } from '@/app/testing/test-fixtures';
import { StockArticleTableRow } from './stock-article-table-row';

describe('StockArticleTableRow', () => {
  let component: StockArticleTableRow;
  let fixture: ComponentFixture<StockArticleTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticleTableRow],
      providers: [provideTestAuthRole(UserRoles.Admin), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticleTableRow);
    fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  // th : Name ; td : Brand, Category, [Purchase, VAT], Price, Stock... (purchase columns shown by default)
  const stockCell = () => fixture.nativeElement.querySelectorAll('td')[5] as HTMLElement;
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

  it('should display the images of the article in the details', async () => {
    fixture.componentRef.setInput('images', [TEST_STOCK_IMAGE]);
    fixture.nativeElement.querySelector('tr').click();
    await fixture.whenStable();
    const thumbnail = fixture.nativeElement.querySelector('.details app-stock-image-gallery img') as HTMLImageElement;
    expect(thumbnail.getAttribute('src')).toBe(TEST_STOCK_IMAGE.url);
  });

  it('should disable delete while it has images', async () => {
    const button = () => fixture.nativeElement.querySelector('button.delete') as HTMLButtonElement;
    fixture.componentRef.setInput('images', [TEST_STOCK_IMAGE, { ...TEST_STOCK_IMAGE, id: 2 }]);
    await fixture.whenStable();
    expect(button().disabled).toBe(true);
    expect(button().title).toBe('Delete its 2 images first');
  });

  const statusBadge = () => fixture.nativeElement.querySelector('td .status') as HTMLElement;

  it('should display an "Active" badge for an active article', () => {
    expect(statusBadge().dataset['status']).toBe('active');
    expect(statusBadge().textContent?.trim()).toBe('Active');
  });

  it('should display an "Inactive" badge for an inactive article', async () => {
    fixture.componentRef.setInput('article', { ...TEST_STOCK_ARTICLE, isActive: false });
    await fixture.whenStable();
    expect(statusBadge().dataset['status']).toBe('inactive');
    expect(statusBadge().textContent?.trim()).toBe('Inactive');
  });
});
