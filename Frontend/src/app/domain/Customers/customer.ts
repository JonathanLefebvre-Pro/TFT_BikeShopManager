import { User } from "../Shared/user";

export interface Customer {
    id: number;
    userId: number;
    vatNumber: string | null;
    isActive: boolean;

    user: User;
}
