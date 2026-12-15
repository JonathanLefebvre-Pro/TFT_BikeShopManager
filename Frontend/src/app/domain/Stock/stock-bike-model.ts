import { EntityBase } from "../Shared/entity-base";

export interface StockBikeModel extends EntityBase {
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
