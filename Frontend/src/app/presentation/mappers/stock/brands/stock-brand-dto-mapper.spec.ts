import { TestBed } from '@angular/core/testing';
import { StockBrandDtoMapper } from './stock-brand-dto-mapper';

describe('StockBrandDtoMapper', () => {
  let service: StockBrandDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockBrandDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
