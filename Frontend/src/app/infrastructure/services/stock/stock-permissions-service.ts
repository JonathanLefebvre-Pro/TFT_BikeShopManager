import { computed, inject, Service } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';
import { getRoleDeniedReason } from '@infrastructure/utilities/role-permission-utility';

// Roles of the stock screens (the API applies the same rules with [Authorize] : here they hide pages / links and
// disable the action buttons that would be refused, with the reason in their tooltip).
// Used by the RoleGuard of the stock routes (data.roles) AND by the screens (menu, buttons) : keep them here.

// Brands, Categories, Locations, VAT rates : pages forbidden to the Mechanic.
export const STOCK_REFERENCE_DATA_ROLES = Object.freeze([UserRoles.Admin, UserRoles.Manager, UserRoles.Seller]);
// Add, Update (edit) and Enable / Disable.
export const STOCK_WRITE_ROLES = Object.freeze([UserRoles.Admin, UserRoles.Manager, UserRoles.Seller]);
// Delete.
export const STOCK_DELETE_ROLES = Object.freeze([UserRoles.Admin]);
// Read (lists) : every role.

@Service()
export class StockPermissions {
  private readonly authService = inject(AuthService);

  public readonly canAccessReferenceData = computed(() => this.authService.hasAnyRoles(STOCK_REFERENCE_DATA_ROLES));
  public readonly canWrite = computed(() => this.authService.hasAnyRoles(STOCK_WRITE_ROLES));
  public readonly canDelete = computed(() => this.authService.hasAnyRoles(STOCK_DELETE_ROLES));

  // Tooltip (string or null) of an action button disabled by the role, or null when the role allows the action.
  public readonly writeDeniedReason = computed(() =>
    this.canWrite() ? null : getRoleDeniedReason(STOCK_WRITE_ROLES),
  );
  public readonly deleteDeniedReason = computed(() =>
    this.canDelete() ? null : getRoleDeniedReason(STOCK_DELETE_ROLES),
  );
}
