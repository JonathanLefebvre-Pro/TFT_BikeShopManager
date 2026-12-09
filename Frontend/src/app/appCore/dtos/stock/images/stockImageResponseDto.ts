export interface StockImageResponseDto {
    id: number;
    articleId: number | null;
    bikeModelId: number | null;
    url: string;
    imageName: string;
    createdAt: Date;
    updatedAt: Date;
}
