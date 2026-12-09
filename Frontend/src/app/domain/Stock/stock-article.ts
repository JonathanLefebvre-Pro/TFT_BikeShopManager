import { StockEntityBase } from "./stock-entity-base";

export interface StockArticle extends StockEntityBase {
    name: string;
    brandId: number;
    description: string | null;
    categoryId: number;
    purchasePriceExclVat: number;
    salePriceInclVat: number;
    vatRateId: number;
    availableQuantity: number;
    minQuantity: number;
    maxQuantity: number | null;
    ean: string | null;
    isActive: boolean;
}
