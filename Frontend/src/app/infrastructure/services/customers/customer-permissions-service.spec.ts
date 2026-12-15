import { TestBed } from '@angular/core/testing';
import { UserRoles } from '@appCore/enum/role-enum';
import { provideTestAuthRole } from '@/app/testing/test-auth';
import { CustomerPermissions } from './customer-permissions-service';

const canWrite = (role: UserRoles) => {
  TestBed.configureTestingModule({ providers: [provideTestAuthRole(role)] });
  return TestBed.inject(CustomerPermissions).canWrite();
};

describe('CustomerPermissions', () => {
  for (const role of [UserRoles.Admin, UserRoles.Manager, UserRoles.Seller]) {
    it(`${role} : write`, () => expect(canWrite(role)).toBe(true));
  }

  it('Mechanic : read only', () => {
    TestBed.configureTestingModule({ providers: [provideTestAuthRole(UserRoles.Mechanic)] });
    const permissions = TestBed.inject(CustomerPermissions);
    expect(permissions.canWrite()).toBe(false);
    expect(permissions.writeDeniedReason()).toBe(
      'Your role is not allowed to do this action (Admin, Manager or Seller only)',
    );
  });
});
