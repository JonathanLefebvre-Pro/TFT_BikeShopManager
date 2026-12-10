import { StockCategory } from '@domain/Stock/stock-category';

// Full path of a category through its parents, ex : "Components > Brakes > Disc brakes".
export function getStockCategoryPath(category: StockCategory, categories: readonly StockCategory[]): string {
  //Construct a key value pair with category id and category (from categories) 
  // (Map is like a Dictionary<K,V> in C#)
  const byId = new Map(categories.map((c) => [c.id, c]));
  //Create a string array and init with category name
  const names: string[] = [category.name];
  //Create a new Set collection of type number initialized the category id
  // (Set is like HashSet in C# - A collection of values where you only have unique values)
  const visited = new Set<number>([category.id]);
  //Set the first parent category id
  let parentId = category.parentCategoryId;

  //while parent id is not null 
  // and that the visited Set does not have the parent id in this values
  while (parentId !== null && !visited.has(parentId)) {
    //Get the parent category from the byId Map with the parent id
    const parent = byId.get(parentId);
    //if parent is null or undefined -> we exit the while loop
    if (!parent) break;
    //Put the parent name at the begenning of the string array
    names.unshift(parent.name);
    //Add parent id to the set collection
    visited.add(parent.id);
    //Set the new parent category id (can be a number or null)
    parentId = parent.parentCategoryId;
  }

  //Join the elements of names with the '>' character
  return names.join(' > ');
}

// Ids of the category and of all its descendants : none of them can become its parent (cycle).
export function getStockCategorySubtreeIds(id: number, categories: readonly StockCategory[]): Set<number> {
  //Create a Set collection initialized with the id
  const subtree = new Set<number>([id]);
  let added = true;

  while (added) {
    added = false;
    for (const c of categories) {
      //if the category parent category id is not null 
      // and this parent category is is part of the subtree collection
      // and where the subtree collection does not contains the category id
      if (c.parentCategoryId !== null && subtree.has(c.parentCategoryId) && !subtree.has(c.id)) {
        subtree.add(c.id);
        added = true;
      }
    }
  }

  return subtree;
}
