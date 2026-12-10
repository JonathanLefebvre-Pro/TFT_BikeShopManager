import { ComponentFixture, TestBed } from '@angular/core/testing';
import {
  TEST_STOCK_BIKE_MODEL,
  TEST_STOCK_BRAND,
  TEST_STOCK_CATEGORY,
  TEST_STOCK_VAT_RATE,
} from '@/app/testing/test-fixtures';
import { StockBikeModelEditPanel } from './stock-bike-model-edit-panel';

describe('StockBikeModelEditPanel', () => {
  let component: StockBikeModelEditPanel;
  let fixture: ComponentFixture<StockBikeModelEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBikeModelEditPanel);
    fixture.componentRef.setInput('bikeModel', TEST_STOCK_BIKE_MODEL);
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
