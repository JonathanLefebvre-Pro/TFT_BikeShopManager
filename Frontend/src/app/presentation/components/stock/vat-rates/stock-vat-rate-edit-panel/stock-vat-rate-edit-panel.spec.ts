import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TEST_STOCK_VAT_RATE } from '@/app/testing/test-fixtures';
import { StockVatRateEditPanel } from './stock-vat-rate-edit-panel';

describe('StockVatRateEditPanel', () => {
  let component: StockVatRateEditPanel;
  let fixture: ComponentFixture<StockVatRateEditPanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRateEditPanel],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRateEditPanel);
    fixture.componentRef.setInput('vatRate', TEST_STOCK_VAT_RATE);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
