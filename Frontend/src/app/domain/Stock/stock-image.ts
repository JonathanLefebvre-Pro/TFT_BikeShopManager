import { EntityBase } from "../Shared/entity-base";

export interface StockImage extends EntityBase {
    articleId: number | null;
    bikeModelId: number | null;
    url: string;
    imageName: string;
}
