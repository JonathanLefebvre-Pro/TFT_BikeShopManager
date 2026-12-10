import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { apply, form } from '@angular/forms/signals';
import { AddStockArticleFormData } from '@forms/models/stock/articles/addStockArticleFormData';
import { stockArticleValidationSchema } from './stockArticleValidationSchema';

const VALID_ARTICLE: AddStockArticleFormData = {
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

const quantityErrors = (quantities: Partial<AddStockArticleFormData>) => {
  const articleForm = TestBed.runInInjectionContext(() =>
    form(signal<AddStockArticleFormData>({ ...VALID_ARTICLE, ...quantities }), (path) =>
      apply(path, stockArticleValidationSchema),
    ),
  );
  return {
    available: articleForm.availableQuantity().errors().map((e) => e.message),
    max: articleForm.maxQuantity().errors().map((e) => e.message),
  };
};

describe('stockArticleValidationSchema : quantities', () => {
  it('should accept an empty max quantity (no maximum)', () => {
    expect(quantityErrors({ maxQuantity: null })).toEqual({ available: [], max: [] });
  });

  it('should accept a max quantity of 0 (no maximum)', () => {
    expect(quantityErrors({ availableQuantity: 10, minQuantity: 4, maxQuantity: 0 })).toEqual({ available: [], max: [] });
  });

  it('should refuse an available quantity above the max quantity', () => {
    expect(quantityErrors({ availableQuantity: 10, minQuantity: 4, maxQuantity: 8 }).available).toEqual([
      'Available quantity must be less than or equal to max quantity !',
    ]);
  });

  it('should refuse a max quantity below the min quantity', () => {
    expect(quantityErrors({ availableQuantity: 2, minQuantity: 4, maxQuantity: 3 }).max).toEqual([
      'Max quantity must be greater than or equal to min quantity !',
    ]);
  });
});
