import { StockBikeModelResponseDto } from '@/app/appCore/dtos/stock/bike-models/stockBikeModelResponseDto';
import { StockBikeModel } from '@/app/domain/Stock/stock-bike-model';
import { Service } from '@angular/core';

@Service()
export class StockBikeModelDtoMapper {

    public ToStockBikeModelEntity(dto: StockBikeModelResponseDto) : StockBikeModel {
        const stockBikeModel: StockBikeModel = {
            id: dto.id,
            name: dto.name,
            brandId: dto.brandId,
            model: dto.model,
            description: dto.description,
            categoryId: dto.categoryId,
            purchasePriceExclVat: dto.purchasePriceExclVat,
            salePriceInclVat: dto.salePriceInclVat,
            vatRateId: dto.vatRateId,
            ean: dto.ean,
            isActive: dto.isActive,
        };
        return stockBikeModel;
    }

    public ToStockBikeModelEntities(dtos: StockBikeModelResponseDto[]) : StockBikeModel[] {
        return dtos.map((dto) => this.ToStockBikeModelEntity(dto));
    }
}
