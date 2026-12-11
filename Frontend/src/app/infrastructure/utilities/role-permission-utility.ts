import { UserRoles } from '@appCore/enum/role-enum';

// Tooltip of an action button disabled by the role of the connected user, like :
// "Your role is not allowed to do this action (Admin, Manager or Seller only)".
export function getRoleDeniedReason(roles: readonly UserRoles[]): string {
  // "A, B or C" : every role but the last joined with ', ', then ' or ' and the last one.
  const names = roles.length > 1 ? `${roles.slice(0, -1).join(', ')} or ${roles.at(-1)}` : roles.join('');
  return `Your role is not allowed to do this action (${names} only)`;
}
