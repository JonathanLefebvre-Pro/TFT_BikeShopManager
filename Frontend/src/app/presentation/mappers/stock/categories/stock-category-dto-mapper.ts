import { StockCategoryResponseDto } from '@/app/appCore/dtos/stock/categories/stockCategoryResponseDto';
import { StockCategory } from '@/app/domain/Stock/stock-category';
import { Service } from '@angular/core';

@Service()
export class StockCategoryDtoMapper {

    public ToStockCategoryEntity(dto: StockCategoryResponseDto) : StockCategory {
        const stockCategory: StockCategory = {
            id: dto.id,
            name: dto.name,
            description: dto.description,
            parentCategoryId: dto.parentCategoryId,
            domain: dto.domain,
        };
        return stockCategory;
    }

    public ToStockCategoryEntities(dtos: StockCategoryResponseDto[]) : StockCategory[] {
        return dtos.map((dto) => this.ToStockCategoryEntity(dto));
    }
}
