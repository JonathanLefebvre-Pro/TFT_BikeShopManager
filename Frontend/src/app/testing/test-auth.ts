import { Provider } from '@angular/core';
import { UserRoles } from '@appCore/enum/role-enum';
import { AuthService } from '@infrastructure/services/auth/auth-service';

// Replaces AuthService in a TestBed : the connected user has the given role (null = not connected).
export function provideTestAuthRole(role: UserRoles | null): Provider {
  return {
    provide: AuthService,
    useValue: { hasAnyRoles: <T>(roles: T[]) => role !== null && roles.includes(role as T) },
  };
}
