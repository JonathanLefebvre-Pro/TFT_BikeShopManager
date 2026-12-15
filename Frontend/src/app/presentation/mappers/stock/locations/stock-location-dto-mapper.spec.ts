import { TestBed } from '@angular/core/testing';
import { StockLocationDtoMapper } from './stock-location-dto-mapper';

describe('StockLocationDtoMapper', () => {
  let service: StockLocationDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockLocationDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
