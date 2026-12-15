import { inject, Service } from '@angular/core';
import { forkJoin, map, Observable } from 'rxjs';
import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBrand } from '@domain/Stock/stock-brand';
import { StockCategory } from '@domain/Stock/stock-category';
import { StockLocation } from '@domain/Stock/stock-location';
import { StockVatRate } from '@domain/Stock/stock-vat-rate';
import { StockBikeModelService } from '@infrastructure/services/stock/stock-bike-model-service';
import { StockBrandService } from '@infrastructure/services/stock/stock-brand-service';
import { StockCategoryService } from '@infrastructure/services/stock/stock-category-service';
import { StockLocationService } from '@infrastructure/services/stock/stock-location-service';
import { StockVatRateService } from '@infrastructure/services/stock/stock-vat-rate-service';
import { StockBikeModelDtoMapper } from '@mappers/stock/bike-models/stock-bike-model-dto-mapper';
import { StockBrandDtoMapper } from '@mappers/stock/brands/stock-brand-dto-mapper';
import { StockCategoryDtoMapper } from '@mappers/stock/categories/stock-category-dto-mapper';
import { StockLocationDtoMapper } from '@mappers/stock/locations/stock-location-dto-mapper';
import { StockVatRateDtoMapper } from '@mappers/stock/vat-rates/stock-vat-rate-dto-mapper';

// Reference data needed by the Article and BikeModel screens.
// The API only returns ids (brandId, categoryId, vatRateId) : the labels are constructed from these lists.
export interface StockProductReferenceData {
  brands: StockBrand[];
  categories: StockCategory[];
  vatRates: StockVatRate[];
}

// Reference data needed by the BikeUnit screens : models (with their brand for the label) and locations.
export interface StockBikeUnitReferenceData {
  bikeModels: StockBikeModel[];
  brands: StockBrand[];
  locations: StockLocation[];
}

@Service()
export class StockReferenceDataLoader {
  //Services
  private readonly brandService = inject(StockBrandService);
  private readonly categoryService = inject(StockCategoryService);
  private readonly vatRateService = inject(StockVatRateService);
  private readonly bikeModelService = inject(StockBikeModelService);
  private readonly locationService = inject(StockLocationService);
  //Dto mappers
  private readonly brandDtoMapper = inject(StockBrandDtoMapper);
  private readonly categoryDtoMapper = inject(StockCategoryDtoMapper);
  private readonly vatRateDtoMapper = inject(StockVatRateDtoMapper);
  private readonly bikeModelDtoMapper = inject(StockBikeModelDtoMapper);
  private readonly locationDtoMapper = inject(StockLocationDtoMapper);

  public loadProductReferenceData(): Observable<StockProductReferenceData> {
    //Send 3 calls at the same time
    //Convert each dto to entity in a map loop
    //And return on object at the end
    return forkJoin({
      brands: this.brandService.get().pipe(map((dtos) => this.brandDtoMapper.ToStockBrandEntities(dtos))),
      categories: this.categoryService.get().pipe(map((dtos) => this.categoryDtoMapper.ToStockCategoryEntities(dtos))),
      vatRates: this.vatRateService.get().pipe(map((dtos) => this.vatRateDtoMapper.ToStockVatRateEntities(dtos))),
    });
  }

  public loadBikeUnitReferenceData(): Observable<StockBikeUnitReferenceData> {
    return forkJoin({
      bikeModels: this.bikeModelService.get().pipe(map((dtos) => this.bikeModelDtoMapper.ToStockBikeModelEntities(dtos))),
      brands: this.brandService.get().pipe(map((dtos) => this.brandDtoMapper.ToStockBrandEntities(dtos))),
      locations: this.locationService.get().pipe(map((dtos) => this.locationDtoMapper.ToStockLocationEntities(dtos))),
    });
  }
}
