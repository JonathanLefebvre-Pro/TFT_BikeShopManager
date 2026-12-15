import { TestBed } from '@angular/core/testing';
import { StockCategoryFormDtoMapper } from './stock-category-form-dto-mapper';

describe('StockCategoryFormDtoMapper', () => {
  let service: StockCategoryFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockCategoryFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
