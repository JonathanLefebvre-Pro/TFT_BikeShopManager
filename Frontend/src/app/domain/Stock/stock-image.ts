import { StockEntityBase } from "./stock-entity-base";

export interface StockImage extends StockEntityBase {
    articleId: number | null;
    bikeModelId: number | null;
    url: string;
    imageName: string;
}
