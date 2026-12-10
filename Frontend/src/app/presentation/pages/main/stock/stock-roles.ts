import { UserRoles } from '@appCore/enum/role-enum';

// Roles allowed on the stock referentials (Brands, Categories, Locations, VAT rates) :
// used by the RoleGuard of stock.routes.ts AND by the sub-menu of stock-page, keep them together.
// Mechanic : no access (pages hidden in the menu, routes redirected to /error).
export const STOCK_REFERENTIAL_ROLES: UserRoles[] = [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller];
