export interface StockBikeModelResponseDto {
    id: number;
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
    createdAt: Date;
    updatedAt: Date;
}
