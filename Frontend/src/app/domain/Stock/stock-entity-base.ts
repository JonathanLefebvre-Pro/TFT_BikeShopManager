import { EntityBase } from "../Shared/entity-base";

export interface StockEntityBase extends EntityBase {
    createdAt: Date;
    updatedAt: Date;
}
