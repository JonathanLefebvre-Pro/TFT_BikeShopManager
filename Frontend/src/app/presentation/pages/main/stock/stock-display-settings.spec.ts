import { TestBed } from '@angular/core/testing';
import { StockDisplaySettings } from './stock-display-settings';

describe('StockDisplaySettings', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
  });

  it('should show the purchase prices by default', () => {
    expect(TestBed.inject(StockDisplaySettings).showPurchasePrices()).toBe(true);
  });

  it('should keep the choice in localStorage', () => {
    const settings = TestBed.inject(StockDisplaySettings);
    settings.toggleShowPurchasePrices();
    TestBed.tick();
    expect(settings.showPurchasePrices()).toBe(false);
    expect(localStorage.getItem('stock.showPurchasePrices')).toBe('false');
  });

  it('should read a previous choice', () => {
    localStorage.setItem('stock.showPurchasePrices', 'false');
    expect(TestBed.inject(StockDisplaySettings).showPurchasePrices()).toBe(false);
  });
});
