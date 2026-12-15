import { TEST_STOCK_BIKE_MODEL, TEST_STOCK_BRAND } from '@/app/testing/test-fixtures';
import { getStockBikeModelLabel, getStockBikeUnitStatusLabel } from './stock-bike-unit-utility';

describe('stock-bike-unit-utility', () => {
  it('should give a readable status label', () => {
    expect(getStockBikeUnitStatusLabel('InStock')).toBe('In stock');
    expect(getStockBikeUnitStatusLabel('Sold')).toBe('Sold');
    expect(getStockBikeUnitStatusLabel('Unknown')).toBe('Unknown');
  });

  it('should build the bike model label with its brand', () => {
    expect(getStockBikeModelLabel(TEST_STOCK_BIKE_MODEL, [TEST_STOCK_BRAND])).toBe('Trek Domane SL 5 Gen 4');
    expect(getStockBikeModelLabel(TEST_STOCK_BIKE_MODEL, [])).toBe('Domane SL 5 Gen 4');
  });
});
