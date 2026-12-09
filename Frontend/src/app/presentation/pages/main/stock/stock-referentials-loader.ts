import { inject, Service } from '@angular/core';
import { forkJoin, map, Observable } from 'rxjs';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockBrandService } from '@infrastructure/services/stock/stock-brand-service';
import { StockCategoryService } from '@infrastructure/services/stock/stock-category-service';
import { StockVatRateService } from '@infrastructure/services/stock/stock-vat-rate-service';
import { StockBrandDtoMapper } from '@mappers/stock/brands/stock-brand-dto-mapper';
import { StockCategoryDtoMapper } from '@mappers/stock/categories/stock-category-dto-mapper';
import { StockVatRateDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-dto-mapper';

// Referentials needed by the Article and BikeModel screens (select lists, labels in the tables).
// The API only returns ids (brandId, categoryId, vatRateId) : the labels come from these lists.
export interface StockProductReferentials {
  brands: StockBrand[];
  categories: StockCategory[];
  vatRates: StockVatRate[];
}

@Service()
export class StockReferentialsLoader {
  private readonly brandService = inject(StockBrandService);
  private readonly categoryService = inject(StockCategoryService);
  private readonly vatRateService = inject(StockVatRateService);
  private readonly brandDtoMapper = inject(StockBrandDtoMapper);
  private readonly categoryDtoMapper = inject(StockCategoryDtoMapper);
  private readonly vatRateDtoMapper = inject(StockVatRateDtoMapper);

  public loadProductReferentials(): Observable<StockProductReferentials> {
    return forkJoin({
      brands: this.brandService.get().pipe(map((dtos) => this.brandDtoMapper.ToStockBrandEntities(dtos))),
      categories: this.categoryService.get().pipe(map((dtos) => this.categoryDtoMapper.ToStockCategoryEntities(dtos))),
      vatRates: this.vatRateService.get().pipe(map((dtos) => this.vatRateDtoMapper.ToStockVatRateEntities(dtos))),
    });
  }
}
