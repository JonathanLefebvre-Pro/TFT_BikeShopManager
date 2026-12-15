import { StockBrandResponseDto } from '@/app/appCore/dtos/stock/brands/stockBrandResponseDto';
import { StockBrand } from '@/app/domain/Stock/stock-brand';
import { Service } from '@angular/core';

@Service()
export class StockBrandDtoMapper {

    public ToStockBrandEntity(dto: StockBrandResponseDto) : StockBrand {
        const stockBrand: StockBrand = {
            id: dto.id,
            name: dto.name,
        };
        return stockBrand;
    }

    public ToStockBrandEntities(dtos: StockBrandResponseDto[]) : StockBrand[] {
        return dtos.map((dto) => this.ToStockBrandEntity(dto));
    }
}
