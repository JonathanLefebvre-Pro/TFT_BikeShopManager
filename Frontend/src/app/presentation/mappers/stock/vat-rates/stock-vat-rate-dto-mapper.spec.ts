import { TestBed } from '@angular/core/testing';
import { StockVatRateDtoMapper } from './stock-vat-rate-dto-mapper';

describe('StockVatRateDtoMapper', () => {
  let service: StockVatRateDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockVatRateDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
