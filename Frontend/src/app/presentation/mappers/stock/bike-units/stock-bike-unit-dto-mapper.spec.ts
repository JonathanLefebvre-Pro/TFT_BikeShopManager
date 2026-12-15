import { TestBed } from '@angular/core/testing';
import { StockBikeUnitDtoMapper } from './stock-bike-unit-dto-mapper';

describe('StockBikeUnitDtoMapper', () => {
  let service: StockBikeUnitDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBikeUnitDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
