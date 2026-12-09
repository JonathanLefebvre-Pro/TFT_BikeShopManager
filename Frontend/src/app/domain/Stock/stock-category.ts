import { StockEntityBase } from "./stock-entity-base";

export interface StockCategory extends StockEntityBase {
    name: string;
    description: string | null;
    parentCategoryId: number | null;
    domain: string;
}
