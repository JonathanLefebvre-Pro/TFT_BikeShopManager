import { TestBed } from '@angular/core/testing';
import { AddStockArticleFormData } from '@forms/models/stock/articles/addStockArticleFormData';
import { StockArticleFormDtoMapper } from './stock-article-form-dto-mapper';

const FORM_DATA: AddStockArticleFormData = {
  name: 'Inner tube',
  brandId: 1,
  description: '',
  categoryId: 1,
  purchasePriceExclVat: 4.5,
  salePriceInclVat: 9.99,
  vatRateId: 1,
  availableQuantity: 10,
  minQuantity: 4,
  maxQuantity: null,
  ean: '',
};

describe('StockArticleFormDtoMapper', () => {
  let service: StockArticleFormDtoMapper;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StockArticleFormDtoMapper);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should send a max quantity of 0 or empty as null (no maximum)', () => {
    expect(service.ToStockArticleAddDto({ ...FORM_DATA, maxQuantity: 0 }).maxQuantity).toBeNull();
    expect(service.ToStockArticleAddDto({ ...FORM_DATA, maxQuantity: null }).maxQuantity).toBeNull();
    expect(service.ToStockArticleUpdateDto({ ...FORM_DATA, maxQuantity: 0 }).maxQuantity).toBeNull();
  });

  it('should keep a real max quantity', () => {
    expect(service.ToStockArticleAddDto({ ...FORM_DATA, maxQuantity: 20 }).maxQuantity).toBe(20);
  });

  it('should send empty optional texts as null', () => {
    const dto = service.ToStockArticleAddDto(FORM_DATA);
    expect(dto.description).toBeNull();
    expect(dto.ean).toBeNull();
  });
});
