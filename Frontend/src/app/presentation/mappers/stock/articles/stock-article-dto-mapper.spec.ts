import { TestBed } from '@angular/core/testing';
import { StockArticleDtoMapper } from './stock-article-dto-mapper';

describe('StockArticleDtoMapper', () => {
  let service: StockArticleDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockArticleDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
