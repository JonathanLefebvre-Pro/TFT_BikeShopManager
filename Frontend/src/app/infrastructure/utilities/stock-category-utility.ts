import { StockCategory } from '@domain/Stock/stock-category';

// Full path of a category through its parents, ex : "Components > Brakes > Disc brakes".
export function getStockCategoryPath(category: StockCategory, categories: readonly StockCategory[]): string {
  const byId = new Map(categories.map((c) => [c.id, c]));
  const names: string[] = [category.name];
  const visited = new Set<number>([category.id]);
  let parentId = category.parentCategoryId;
  while (parentId !== null && !visited.has(parentId)) {
    const parent = byId.get(parentId);
    if (!parent) break;
    names.unshift(parent.name);
    visited.add(parent.id);
    parentId = parent.parentCategoryId;
  }
  return names.join(' > ');
}

// Ids of the category and of all its descendants : none of them can become its parent (cycle).
export function getStockCategorySubtreeIds(id: number, categories: readonly StockCategory[]): Set<number> {
  const subtree = new Set<number>([id]);
  let added = true;
  while (added) {
    added = false;
    for (const c of categories) {
      if (c.parentCategoryId !== null && subtree.has(c.parentCategoryId) && !subtree.has(c.id)) {
        subtree.add(c.id);
        added = true;
      }
    }
  }
  return subtree;
}
