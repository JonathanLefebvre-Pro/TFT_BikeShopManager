import { UserRoles } from '@appCore/enum/role-enum';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { routes } from './stock.routes';

const routeOf = (path: string) => routes.find((r) => r.path === path)!;

describe('stock.routes', () => {
  for (const path of ['brands', 'categories', 'locations', 'vat-rates']) {
    it(`should forbid "${path}" to a mechanic`, () => {
      const route = routeOf(path);
      expect(route.canActivate).toContain(RoleGuard);
      expect(route.data?.['roles']).toEqual([UserRoles.Admin, UserRoles.Manager, UserRoles.Seller]);
    });
  }

  for (const path of ['articles', 'bike-models', 'bike-units']) {
    it(`should leave "${path}" open to every role`, () => {
      expect(routeOf(path).canActivate).toBeUndefined();
    });
  }
});
