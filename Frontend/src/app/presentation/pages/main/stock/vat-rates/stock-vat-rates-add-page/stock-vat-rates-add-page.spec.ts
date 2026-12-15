import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockVatRatesAddPage } from './stock-vat-rates-add-page';

describe('StockVatRatesAddPage', () => {
  let component: StockVatRatesAddPage;
  let fixture: ComponentFixture<StockVatRatesAddPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRatesAddPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRatesAddPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
