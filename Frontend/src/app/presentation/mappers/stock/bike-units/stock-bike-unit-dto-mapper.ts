import { StockBikeUnitResponseDto } from '@/app/appCore/dtos/stock/bike-units/stockBikeUnitResponseDto';
import { StockBikeUnit } from '@/app/domain/Stock/stock-bike-unit';
import { Service } from '@angular/core';

@Service()
export class StockBikeUnitDtoMapper {

    public ToStockBikeUnitEntity(dto: StockBikeUnitResponseDto) : StockBikeUnit {
        const stockBikeUnit: StockBikeUnit = {
            id: dto.id,
            bikeModelId: dto.bikeModelId,
            serialNumber: dto.serialNumber,
            locationId: dto.locationId,
            status: dto.status,
        };
        return stockBikeUnit;
    }

    public ToStockBikeUnitEntities(dtos: StockBikeUnitResponseDto[]) : StockBikeUnit[] {
        return dtos.map((dto) => this.ToStockBikeUnitEntity(dto));
    }
}
