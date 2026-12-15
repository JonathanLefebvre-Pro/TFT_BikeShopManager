import { TestBed } from '@angular/core/testing';
import { StockBikeModelFormDtoMapper } from './stock-bike-model-form-dto-mapper';

describe('StockBikeModelFormDtoMapper', () => {
  let service: StockBikeModelFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBikeModelFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
