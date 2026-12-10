export interface StockBikeModelUpdateDto {
    name: string;
    brandId: number;
    model: string;
    description: string | null;
    categoryId: number;
    purchasePriceExclVat: number;
    salePriceInclVat: number;
    vatRateId: number;
    ean: string | null;
}
