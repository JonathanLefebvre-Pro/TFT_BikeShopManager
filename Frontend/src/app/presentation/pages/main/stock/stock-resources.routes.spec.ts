import { Routes } from '@angular/router';
import { RoleGuard } from '@infrastructure/guards/RoleGuards';
import { STOCK_WRITE_ROLES } from '@infrastructure/services/stock/stock-permissions-service';
import { routes as articleRoutes } from './articles/stock-articles.routes';
import { routes as bikeModelRoutes } from './bike-models/stock-bike-models.routes';
import { routes as bikeUnitRoutes } from './bike-units/stock-bike-units.routes';
import { routes as brandRoutes } from './brands/stock-brands.routes';
import { routes as categoryRoutes } from './categories/stock-categories.routes';
import { routes as locationRoutes } from './locations/stock-locations.routes';
import { routes as vatRateRoutes } from './vat-rates/stock-vat-rates.routes';

const RESOURCES: Record<string, Routes> = {
  articles: articleRoutes,
  'bike-models': bikeModelRoutes,
  'bike-units': bikeUnitRoutes,
  brands: brandRoutes,
  categories: categoryRoutes,
  locations: locationRoutes,
  'vat-rates': vatRateRoutes,
};

describe('stock resources routes', () => {
  for (const [name, routes] of Object.entries(RESOURCES)) {
    it(`${name} : list open, add and edit restricted to the write roles`, () => {
      const route = (path: string) => routes.find((r) => r.path === path)!;
      expect(route('').canActivate).toBeUndefined();
      for (const path of ['add', 'edit/:id']) {
        expect(route(path).canActivate).toContain(RoleGuard);
        expect(route(path).data?.['roles']).toEqual(STOCK_WRITE_ROLES);
      }
    });
  }
});
