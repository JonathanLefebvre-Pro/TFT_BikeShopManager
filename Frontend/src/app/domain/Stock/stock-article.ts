import { EntityBase } from "../Shared/entity-base";

export interface StockArticle extends EntityBase {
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
