import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_ARTICLE } from '@/app/testing/test-fixtures';
import { StockArticleTableRow } from './stock-article-table-row';

describe('StockArticleTableRow', () => {
  let component: StockArticleTableRow;
  let fixture: ComponentFixture<StockArticleTableRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticleTableRow],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticleTableRow);
    fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  const stockCell = () => fixture.nativeElement.querySelectorAll('td')[4] as HTMLElement;

  it('should create', () => {
    expect(component).toBeTruthy();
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
