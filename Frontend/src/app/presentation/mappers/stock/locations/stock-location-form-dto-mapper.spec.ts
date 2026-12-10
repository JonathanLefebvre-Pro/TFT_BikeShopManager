import { TestBed } from '@angular/core/testing';
import { StockLocationFormDtoMapper } from './stock-location-form-dto-mapper';

describe('StockLocationFormDtoMapper', () => {
  let service: StockLocationFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockLocationFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
