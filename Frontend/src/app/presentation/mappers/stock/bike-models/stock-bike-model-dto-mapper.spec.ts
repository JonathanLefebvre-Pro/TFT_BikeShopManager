import { TestBed } from '@angular/core/testing';
import { StockBikeModelDtoMapper } from './stock-bike-model-dto-mapper';

describe('StockBikeModelDtoMapper', () => {
  let service: StockBikeModelDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBikeModelDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
