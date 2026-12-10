import { EntityBase } from "../Shared/entity-base";

export interface StockBikeUnit extends EntityBase {
    bikeModelId: number;
    serialNumber: string;
    locationId: number;
    status: string;
}
