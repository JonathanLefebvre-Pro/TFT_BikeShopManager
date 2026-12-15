import { Role } from "../Roles/role";
import { User } from "../Shared/user";

export interface Employee
{
    id: number;
    userId: number;

    hiredAt: Date;
    contractEndAt: Date | null; 
    isActive: boolean;

    user: User;
    role: Role;
}