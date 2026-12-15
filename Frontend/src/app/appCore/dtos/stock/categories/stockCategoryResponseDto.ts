export interface StockCategoryResponseDto {
    id: number;
    name: string;
    description: string | null;
    parentCategoryId: number | null;
    domain: string;
}
