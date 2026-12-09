import { StockEntityBase } from "./stock-entity-base";

export interface StockBikeUnit extends StockEntityBase {
    bikeModelId: number;
    serialNumber: string;
    locationId: number;
    status: string;
}
