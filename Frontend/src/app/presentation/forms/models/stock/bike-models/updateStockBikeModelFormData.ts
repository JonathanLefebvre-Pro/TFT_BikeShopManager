export interface UpdateStockBikeModelFormData {
    name: string;
    brandId: number;
    model: string;
    description: string;
    categoryId: number;
    purchasePriceExclVat: number;
    salePriceInclVat: number;
    vatRateId: number;
    ean: string;
}
