import { StockCategory } from '@domain/Stock/stock-category';
import { getStockCategoryPath, getStockCategorySubtreeIds } from './stock-category-utility';

const category = (id: number, name: string, parentCategoryId: number | null): StockCategory => ({
  id,
  name,
  description: null,
  parentCategoryId,
  domain: 'Article',
});

const CATEGORIES: StockCategory[] = [
  category(1, 'Components', null),
  category(2, 'Brakes', 1),
  category(3, 'Disc brakes', 2),
  category(4, 'Tyres', null),
];

describe('stock-category-utility', () => {
  it('should build the full path of a category', () => {
    expect(getStockCategoryPath(CATEGORIES[2], CATEGORIES)).toBe('Components > Brakes > Disc brakes');
    expect(getStockCategoryPath(CATEGORIES[3], CATEGORIES)).toBe('Tyres');
  });

  it('should return the category and all its descendants', () => {
    expect([...getStockCategorySubtreeIds(1, CATEGORIES)].sort()).toEqual([1, 2, 3]);
    expect([...getStockCategorySubtreeIds(4, CATEGORIES)]).toEqual([4]);
  });
});
