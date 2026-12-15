import { computed, inject, Service } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';
import { getRoleDeniedReason } from '@infrastructure/utilities/role-permission-utility';

// Roles of the employees screens (the API applies the same rules : every /api/Employee endpoint) : here they
// protect the routes, hide the "List" tab and the "+ Add" link, and disable the action buttons that would be
// refused, with the reason in their tooltip. "My Profile" (/api/AuthUser) is open to every role.
// Used by the RoleGuard of the employees routes (data.roles) AND by the screens : keep them here.

// Read (list).
export const EMPLOYEE_READ_ROLES = Object.freeze([UserRoles.Admin, UserRoles.Manager]);
// Add, Update (edit) and Enable / Disable.
export const EMPLOYEE_WRITE_ROLES = Object.freeze([UserRoles.Admin, UserRoles.Manager]);

@Service()
export class EmployeePermissions {
  private readonly authService = inject(AuthService);

  public readonly canRead = computed(() => this.authService.hasAnyRoles(EMPLOYEE_READ_ROLES));
  public readonly canWrite = computed(() => this.authService.hasAnyRoles(EMPLOYEE_WRITE_ROLES));

  // Tooltip of an action button disabled by the role, or null when the role allows the action.
  public readonly writeDeniedReason = computed(() =>
    this.canWrite() ? null : getRoleDeniedReason(EMPLOYEE_WRITE_ROLES),
  );
}
