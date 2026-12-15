import { TestBed } from '@angular/core/testing';
import { StockImageDtoMapper } from './stock-image-dto-mapper';

describe('StockImageDtoMapper', () => {
  let service: StockImageDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockImageDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
