import { TestBed } from '@angular/core/testing';
import { StockCategoryDtoMapper } from './stock-category-dto-mapper';

describe('StockCategoryDtoMapper', () => {
  let service: StockCategoryDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockCategoryDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
