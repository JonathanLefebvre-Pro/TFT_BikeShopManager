import { TestBed } from '@angular/core/testing';
import { StockBrandFormDtoMapper } from './stock-brand-form-dto-mapper';

describe('StockBrandFormDtoMapper', () => {
  let service: StockBrandFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBrandFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
