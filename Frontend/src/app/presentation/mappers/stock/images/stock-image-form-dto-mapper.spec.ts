import { TestBed } from '@angular/core/testing';
import { StockImageFormDtoMapper } from './stock-image-form-dto-mapper';

describe('StockImageFormDtoMapper', () => {
  let service: StockImageFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockImageFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
