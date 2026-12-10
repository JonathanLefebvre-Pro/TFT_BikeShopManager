import { computed, inject, Service } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';

// Roles of the stock screens (the API applies the same rules with [Authorize] : here they hide pages / links and
// disable the action buttons that would be refused, with the reason in their tooltip).
// Used by the RoleGuard of the stock routes (data.roles) AND by the screens (menu, buttons) : keep them here.

// Brands, Categories, Locations, VAT rates : pages forbidden to the Mechanic.
export const STOCK_REFERENTIAL_ROLES: UserRoles[] = [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller];
// Add, Update (edit) and Enable / Disable.
export const STOCK_WRITE_ROLES: UserRoles[] = [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller];
// Delete.
export const STOCK_DELETE_ROLES: UserRoles[] = [UserRoles.Admin];
// Read (lists) : every role.

// Ex : "Your role is not allowed to do this action (Admin, Manager or Seller only)".
function getDeniedReason(roles: UserRoles[]): string {
  const names = roles.length > 1 ? `${roles.slice(0, -1).join(', ')} or ${roles.at(-1)}` : roles.join('');
  return `Your role is not allowed to do this action (${names} only)`;
}

@Service()
export class StockPermissions {
  private readonly authService = inject(AuthService);

  public readonly canAccessReferentials = computed(() => this.hasAnyRoles(STOCK_REFERENTIAL_ROLES));
  public readonly canWrite = computed(() => this.hasAnyRoles(STOCK_WRITE_ROLES));
  public readonly canDelete = computed(() => this.hasAnyRoles(STOCK_DELETE_ROLES));

  // Tooltip of an action button disabled by the role, or null when the role allows the action.
  public readonly writeDeniedReason = computed(() =>
    this.canWrite() ? null : getDeniedReason(STOCK_WRITE_ROLES),
  );
  public readonly deleteDeniedReason = computed(() =>
    this.canDelete() ? null : getDeniedReason(STOCK_DELETE_ROLES),
  );

  private hasAnyRoles(roles: UserRoles[]): boolean {
    return this.authService.hasAnyRoles<UserRoles>(roles);
  }
}
