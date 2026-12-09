export interface StockCategoryAddDto {
    name: string;
    description: string | null;
    parentCategoryId: number | null;
    domain: string;
}
