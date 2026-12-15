import { StockImageResponseDto } from '@/app/appCore/dtos/stock/images/stockImageResponseDto';
import { StockImage } from '@/app/domain/Stock/stock-image';
import { Service } from '@angular/core';

@Service()
export class StockImageDtoMapper {

    public ToStockImageEntity(dto: StockImageResponseDto) : StockImage {
        const stockImage: StockImage = {
            id: dto.id,
            articleId: dto.articleId,
            bikeModelId: dto.bikeModelId,
            url: dto.url,
            imageName: dto.imageName,
        };
        return stockImage;
    }

    public ToStockImageEntities(dtos: StockImageResponseDto[]) : StockImage[] {
        return dtos.map((dto) => this.ToStockImageEntity(dto));
    }
}
