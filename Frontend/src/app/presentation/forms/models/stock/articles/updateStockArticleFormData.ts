export interface UpdateStockArticleFormData {
    name: string;
    brandId: number;
    description: string;
    categoryId: number;
    purchasePriceExclVat: number;
    salePriceInclVat: number;
    vatRateId: number;
    availableQuantity: number;
    minQuantity: number;
    maxQuantity: number | null;
    ean: string;
}
