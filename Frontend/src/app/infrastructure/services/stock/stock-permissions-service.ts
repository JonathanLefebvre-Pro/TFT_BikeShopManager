import { computed, inject, Service } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';

// Roles of the stock screens (the API applies the same rules with [Authorize] : here they only hide what would be refused).
// Used by the RoleGuard of the stock routes (data.roles) AND by the screens (menu, buttons) : keep them here.

// Brands, Categories, Locations, VAT rates : pages forbidden to the Mechanic.
export const STOCK_REFERENTIAL_ROLES: UserRoles[] = [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller];
// Add, Update (edit) and Enable / Disable.
export const STOCK_WRITE_ROLES: UserRoles[] = [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller];
// Delete.
export const STOCK_DELETE_ROLES: UserRoles[] = [UserRoles.Admin];
// Read (lists) : every role.

@Service()
export class StockPermissions {
  private readonly authService = inject(AuthService);

  public readonly canAccessReferentials = computed(() => this.hasAnyRoles(STOCK_REFERENTIAL_ROLES));
  public readonly canWrite = computed(() => this.hasAnyRoles(STOCK_WRITE_ROLES));
  public readonly canDelete = computed(() => this.hasAnyRoles(STOCK_DELETE_ROLES));

  private hasAnyRoles(roles: UserRoles[]): boolean {
    return this.authService.hasAnyRoles<UserRoles>(roles);
  }
}
