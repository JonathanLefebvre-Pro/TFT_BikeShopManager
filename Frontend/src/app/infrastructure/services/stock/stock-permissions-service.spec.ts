import { TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { StockPermissions } from './stock-permissions-service';

const permissionsOf = (role: UserRoles) => {
  TestBed.configureTestingModule({ providers: [provideTestAuthRole(role)] });
  const permissions = TestBed.inject(StockPermissions);
  return {
    referentials: permissions.canAccessReferentials(),
    write: permissions.canWrite(),
    delete: permissions.canDelete(),
  };
};

describe('StockPermissions', () => {
  it('Admin : everything', () => {
    expect(permissionsOf(UserRoles.Admin)).toEqual({ referentials: true, write: true, delete: true });
  });

  it('Manager and Seller : everything but delete', () => {
    expect(permissionsOf(UserRoles.Manager)).toEqual({ referentials: true, write: true, delete: false });
    TestBed.resetTestingModule();
    expect(permissionsOf(UserRoles.Seller)).toEqual({ referentials: true, write: true, delete: false });
  });

  it('Mechanic : read only, no referentials', () => {
    expect(permissionsOf(UserRoles.Mechanic)).toEqual({ referentials: false, write: false, delete: false });
  });
});
