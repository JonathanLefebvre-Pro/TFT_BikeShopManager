import { StockEntityBase } from "./stock-entity-base";

export interface StockBikeModel extends StockEntityBase {
    name: string;
    brandId: number;
    model: string;
    description: string | null;
    categoryId: number;
    purchasePriceExclVat: number;
    salePriceInclVat: number;
    vatRateId: number;
    ean: string | null;
    isActive: boolean;
}
