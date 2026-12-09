import { StockLocationAddDto } from '@/app/appCore/dtos/stock/locations/stockLocationAddDto';
import { StockLocationUpdateDto } from '@/app/appCore/dtos/stock/locations/stockLocationUpdateDto';
import { StockLocation } from '@/app/domain/Stock/stock-location';
import { Service } from '@angular/core';
import { AddStockLocationFormData } from '@presentation/forms/models/stock/locations/addStockLocationFormData';
import { UpdateStockLocationFormData } from '@presentation/forms/models/stock/locations/updateStockLocationFormData';

@Service()
export class StockLocationFormDtoMapper {

    public ToStockLocationAddDto(formData: AddStockLocationFormData) : StockLocationAddDto {
        const stockLocationAddDto: StockLocationAddDto = {
            name: formData.name,
        };
        return stockLocationAddDto;
    }

    public ToStockLocationUpdateDto(formData: UpdateStockLocationFormData) : StockLocationUpdateDto {
        const stockLocationUpdateDto: StockLocationUpdateDto = {
            name: formData.name,
        };
        return stockLocationUpdateDto;
    }

    public ToUpdateStockLocationFormData(stockLocation: StockLocation) : UpdateStockLocationFormData {
        const formData: UpdateStockLocationFormData = {
            name: stockLocation.name,
        };
        return formData;
    }
}
