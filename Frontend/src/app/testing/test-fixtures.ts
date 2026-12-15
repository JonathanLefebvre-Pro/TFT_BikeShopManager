import { Customer } from '@domain/Customers/customer';
import { Employee } from '@domain/Employees/employee';
import { User } from '@domain/Shared/user';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockArticle } from '@domain/Stock/stock-article';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBikeUnit } from '@domain/Stock/stock-bike-unit';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockLocation } from '@domain/Stock/stock-location';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockImage } from '@domain/Stock/stock-image';

export const TEST_USER: User = {
  id: 1,
  firstName: 'John',
  lastName: 'Doe',
  email: null,
  phoneNumber: null,
  address: null,
  city: null,
  zipCode: null,
  country: null,
  birthDate: null,
  allowMarketing: false,
};

export const TEST_CUSTOMER: Customer = {
  id: 1,
  userId: TEST_USER.id,
  vatNumber: null,
  isActive: true,
  user: TEST_USER,
};

export const TEST_EMPLOYEE: Employee = {
  id: 1,
  userId: TEST_USER.id,
  hiredAt: new Date(2024, 0, 1),
  contractEndAt: null,
  isActive: true,
  user: TEST_USER,
  role: { id: 1, name: 'Admin', normalizedName: 'ADMIN' },
};

export const TEST_STOCK_BRAND: StockBrand = {
  id: 1,
  name: 'Trek',
};

export const TEST_STOCK_LOCATION: StockLocation = {
  id: 1,
  name: 'Main warehouse',
};

export const TEST_STOCK_VAT_RATE: StockVatRate = {
  id: 1,
  label: 'Standard',
  rate: 21,
};

export const TEST_STOCK_CATEGORY: StockCategory = {
  id: 1,
  name: 'Components',
  description: null,
  parentCategoryId: null,
  domain: 'Article',
};

export const TEST_STOCK_ARTICLE: StockArticle = {
  id: 1,
  name: 'Inner tube 700x25',
  brandId: TEST_STOCK_BRAND.id,
  description: null,
  categoryId: TEST_STOCK_CATEGORY.id,
  purchasePriceExclVat: 4.5,
  salePriceInclVat: 9.99,
  vatRateId: TEST_STOCK_VAT_RATE.id,
  availableQuantity: 12,
  minQuantity: 5,
  maxQuantity: null,
  ean: null,
  isActive: true,
};

export const TEST_STOCK_BIKE_MODEL: StockBikeModel = {
  id: 1,
  name: 'Domane',
  brandId: TEST_STOCK_BRAND.id,
  model: 'SL 5 Gen 4',
  description: null,
  categoryId: TEST_STOCK_CATEGORY.id,
  purchasePriceExclVat: 1800,
  salePriceInclVat: 2999,
  vatRateId: TEST_STOCK_VAT_RATE.id,
  ean: null,
  isActive: true,
};

export const TEST_STOCK_BIKE_UNIT: StockBikeUnit = {
  id: 1,
  bikeModelId: TEST_STOCK_BIKE_MODEL.id,
  serialNumber: 'WTU123456',
  locationId: TEST_STOCK_LOCATION.id,
  status: 'InStock',
};

export const TEST_STOCK_IMAGE: StockImage = {
  id: 1,
  articleId: TEST_STOCK_ARTICLE.id,
  bikeModelId: null,
  url: 'https://www.example.com/inner-tube.jpg',
  imageName: 'Inner tube front',
};
