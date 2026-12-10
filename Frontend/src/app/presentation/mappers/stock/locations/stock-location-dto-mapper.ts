import { StockLocationResponseDto } from '@/app/appCore/dtos/stock/locations/stockLocationResponseDto';
import { StockLocation } from '@/app/domain/Stock/stock-location';
import { Service } from '@angular/core';

@Service()
export class StockLocationDtoMapper {

    public ToStockLocationEntity(dto: StockLocationResponseDto) : StockLocation {
        const stockLocation: StockLocation = {
            id: dto.id,
            name: dto.name,
        };
        return stockLocation;
    }

    public ToStockLocationEntities(dtos: StockLocationResponseDto[]) : StockLocation[] {
        return dtos.map((dto) => this.ToStockLocationEntity(dto));
    }
}
