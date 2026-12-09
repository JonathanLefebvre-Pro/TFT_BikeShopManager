export interface StockArticleResponseDto {
    id: number;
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
    createdAt: Date;
    updatedAt: Date;
}
