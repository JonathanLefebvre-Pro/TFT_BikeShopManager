import { StockArticleResponseDto } from '@/app/appCore/dtos/stock/articles/stockArticleResponseDto';
import { StockArticle } from '@/app/domain/Stock/stock-article';
import { Service } from '@angular/core';

@Service()
export class StockArticleDtoMapper {

    public ToStockArticleEntity(dto: StockArticleResponseDto) : StockArticle {
        const stockArticle: StockArticle = {
            id: dto.id,
            name: dto.name,
            brandId: dto.brandId,
            description: dto.description,
            categoryId: dto.categoryId,
            purchasePriceExclVat: dto.purchasePriceExclVat,
            salePriceInclVat: dto.salePriceInclVat,
            vatRateId: dto.vatRateId,
            availableQuantity: dto.availableQuantity,
            minQuantity: dto.minQuantity,
            maxQuantity: dto.maxQuantity,
            ean: dto.ean,
            isActive: dto.isActive,
        };
        return stockArticle;
    }

    public ToStockArticleEntities(dtos: StockArticleResponseDto[]) : StockArticle[] {
        return dtos.map((dto) => this.ToStockArticleEntity(dto));
    }
}
