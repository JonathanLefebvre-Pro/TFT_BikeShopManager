import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { form } from '@angular/forms/signals';
import { AddStockBikeModelFormData } from '@forms/models/stock/bike-models/addStockBikeModelFormData';
import { TEST_STOCK_BRAND, TEST_STOCK_CATEGORY, TEST_STOCK_VAT_RATE } from '@/app/testing/test-fixtures';
import { StockBikeModelFormFields } from './stock-bike-model-form-fields';

describe('StockBikeModelFormFields', () => {
  let component: StockBikeModelFormFields;
  let fixture: ComponentFixture<StockBikeModelFormFields>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBikeModelFormFields],
    }).compileComponents();

    const bikeModelForm = TestBed.runInInjectionContext(() =>
      form(
        signal<AddStockBikeModelFormData>({
          name: '',
          brandId: 0,
          model: '',
          description: '',
          categoryId: 0,
          purchasePriceExclVat: 10,
          salePriceInclVat: 24.2,
          vatRateId: TEST_STOCK_VAT_RATE.id,
          ean: '',
        }),
      ),
    );

    fixture = TestBed.createComponent(StockBikeModelFormFields);
    fixture.componentRef.setInput('form', bikeModelForm);
    fixture.componentRef.setInput('brands', [TEST_STOCK_BRAND]);
    fixture.componentRef.setInput('categories', [TEST_STOCK_CATEGORY]);
    fixture.componentRef.setInput('vatRates', [TEST_STOCK_VAT_RATE]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display the sale price excl. VAT and the margin', () => {
    // 24.20 incl. 21 % VAT => 20.00 excl. VAT, margin 20.00 - 10.00 = 10.00
    expect(fixture.nativeElement.querySelector('.info').textContent).toContain('€20.00');
    expect(fixture.nativeElement.querySelector('.info').textContent).toContain('€10.00');
  });
});
