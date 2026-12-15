import { computed, inject, Service } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';
import { getRoleDeniedReason } from '@infrastructure/utilities/role-permission-utility';

// Roles of the customers screens (the API applies the same rules) : here they protect the routes, hide the
// "+ Add" link and disable the action buttons that would be refused, with the reason in their tooltip.
// Used by the RoleGuard of the customers routes (data.roles) AND by the screens : keep them here.

// Add, Update (edit) and Enable / Disable.
export const CUSTOMER_WRITE_ROLES = Object.freeze([UserRoles.Admin, UserRoles.Manager, UserRoles.Seller]);
// Read (list) : every role.

@Service()
export class CustomerPermissions {
  private readonly authService = inject(AuthService);

  public readonly canWrite = computed(() => this.authService.hasAnyRoles(CUSTOMER_WRITE_ROLES));

  // Tooltip of an action button disabled by the role, or null when the role allows the action.
  public readonly writeDeniedReason = computed(() =>
    this.canWrite() ? null : getRoleDeniedReason(CUSTOMER_WRITE_ROLES),
  );
}
