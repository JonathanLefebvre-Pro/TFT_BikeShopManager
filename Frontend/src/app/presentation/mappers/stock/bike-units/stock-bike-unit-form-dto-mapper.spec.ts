import { TestBed } from '@angular/core/testing';
import { StockBikeUnitFormDtoMapper } from './stock-bike-unit-form-dto-mapper';

describe('StockBikeUnitFormDtoMapper', () => {
  let service: StockBikeUnitFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBikeUnitFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
