import { TestBed } from '@angular/core/testing';
import { StockVatRateFormDtoMapper } from './stock-vat-rate-form-dto-mapper';

describe('StockVatRateFormDtoMapper', () => {
  let service: StockVatRateFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockVatRateFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
