import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { StockVatRatesListPage } from './stock-vat-rates-list-page';

describe('StockVatRatesListPage', () => {
  let component: StockVatRatesListPage;
  let fixture: ComponentFixture<StockVatRatesListPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockVatRatesListPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(StockVatRatesListPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
