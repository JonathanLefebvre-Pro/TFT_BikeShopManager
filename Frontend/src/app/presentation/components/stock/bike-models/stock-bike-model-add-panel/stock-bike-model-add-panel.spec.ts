import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  TEST_STOCK_BRAND,
  TEST_STOCK_CATEGORY,
  TEST_STOCK_VAT_RATE,
} from '@/app/testing/test-fixtures';
import { StockBikeModelAddPanel } from './stock-bike-model-add-panel';

describe('StockBikeModelAddPanel', () => {
  let component: StockBikeModelAddPanel;
  let fixture: ComponentFixture<StockBikeModelAddPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelAddPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelAddPanel);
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
