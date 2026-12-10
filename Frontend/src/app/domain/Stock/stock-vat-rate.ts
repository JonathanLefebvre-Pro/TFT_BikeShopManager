import { EntityBase } from "../Shared/entity-base";

export interface StockVatRate extends EntityBase {
    label: string;
    rate: number;
}
