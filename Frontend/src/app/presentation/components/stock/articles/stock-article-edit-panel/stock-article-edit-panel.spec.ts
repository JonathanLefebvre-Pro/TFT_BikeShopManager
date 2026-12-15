import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  TEST_STOCK_ARTICLE,
  TEST_STOCK_BRAND,
  TEST_STOCK_CATEGORY,
  TEST_STOCK_VAT_RATE,
} from '@/app/testing/test-fixtures';
import { StockArticleEditPanel } from './stock-article-edit-panel';

describe('StockArticleEditPanel', () => {
  let component: StockArticleEditPanel;
  let fixture: ComponentFixture<StockArticleEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockArticleEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockArticleEditPanel);
    fixture.componentRef.setInput('article', TEST_STOCK_ARTICLE);
    fixture.componentRef.setInput('brands', [TEST_STOCK_BRAND]);
    fixture.componentRef.setInput('categories', [TEST_STOCK_CATEGORY]);
    fixture.componentRef.setInput('vatRates', [TEST_STOCK_VAT_RATE]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
