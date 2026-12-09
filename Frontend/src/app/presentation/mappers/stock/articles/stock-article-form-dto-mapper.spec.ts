import { TestBed } from '@angular/core/testing';
import { StockArticleFormDtoMapper } from './stock-article-form-dto-mapper';

describe('StockArticleFormDtoMapper', () => {
  let service: StockArticleFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockArticleFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
