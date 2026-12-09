import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockVatRatesEditPage } from './stock-vat-rates-edit-page';

describe('StockVatRatesEditPage', () => {
  let component: StockVatRatesEditPage;
  let fixture: ComponentFixture<StockVatRatesEditPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRatesEditPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRatesEditPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
