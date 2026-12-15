export interface StockCategoryUpdateDto {
    name: string;
    description: string | null;
    parentCategoryId: number | null;
    domain: string;
}
