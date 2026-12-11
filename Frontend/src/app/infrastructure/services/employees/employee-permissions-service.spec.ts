import { TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { EmployeePermissions } from './employee-permissions-service';

const permissionsOf = (role: UserRoles) => {
  TestBed.configureTestingModule({ providers: [provideTestAuthRole(role)] });
  const permissions = TestBed.inject(EmployeePermissions);
  return { read: permissions.canRead(), write: permissions.canWrite() };
};

describe('EmployeePermissions', () => {
  for (const role of [UserRoles.Admin, UserRoles.Manager]) {
    it(`${role} : everything`, () => expect(permissionsOf(role)).toEqual({ read: true, write: true }));
  }

  for (const role of [UserRoles.Seller, UserRoles.Mechanic]) {
    it(`${role} : nothing`, () => expect(permissionsOf(role)).toEqual({ read: false, write: false }));
  }
});
