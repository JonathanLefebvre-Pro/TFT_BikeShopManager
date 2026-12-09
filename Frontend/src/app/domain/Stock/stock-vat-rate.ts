import { StockEntityBase } from "./stock-entity-base";

export interface StockVatRate extends StockEntityBase {
    label: string;
    rate: number;
}
