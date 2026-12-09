import { StockImageAddDto } from '@/app/appCore/dtos/stock/images/stockImageAddDto';
import { StockImageUpdateDto } from '@/app/appCore/dtos/stock/images/stockImageUpdateDto';
import { StockImage } from '@/app/domain/Stock/stock-image';
import { Service } from '@angular/core';
import { AddStockImageFormData } from '@presentation/forms/models/stock/images/addStockImageFormData';
import { UpdateStockImageFormData } from '@presentation/forms/models/stock/images/updateStockImageFormData';

@Service()
export class StockImageFormDtoMapper {

    public ToStockImageAddDto(formData: AddStockImageFormData) : StockImageAddDto {
        const stockImageAddDto: StockImageAddDto = {
            articleId: formData.articleId,
            bikeModelId: formData.bikeModelId,
            url: formData.url,
            imageName: formData.imageName,
        };
        return stockImageAddDto;
    }

    public ToStockImageUpdateDto(formData: UpdateStockImageFormData) : StockImageUpdateDto {
        const stockImageUpdateDto: StockImageUpdateDto = {
            articleId: formData.articleId,
            bikeModelId: formData.bikeModelId,
            url: formData.url,
            imageName: formData.imageName,
        };
        return stockImageUpdateDto;
    }

    public ToUpdateStockImageFormData(stockImage: StockImage) : UpdateStockImageFormData {
        const formData: UpdateStockImageFormData = {
            articleId: stockImage.articleId,
            bikeModelId: stockImage.bikeModelId,
            url: stockImage.url,
            imageName: stockImage.imageName,
        };
        return formData;
    }
}
