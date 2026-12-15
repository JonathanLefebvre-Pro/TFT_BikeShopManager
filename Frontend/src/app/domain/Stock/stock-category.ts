import { EntityBase } from "../Shared/entity-base";

export interface StockCategory extends EntityBase {
    name: string;
    description: string | null;
    parentCategoryId: number | null;
    domain: string;
}
