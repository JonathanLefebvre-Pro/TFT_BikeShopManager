import { StockBikeUnitAddDto } from '@/app/appCore/dtos/stock/bike-units/stockBikeUnitAddDto';
import { StockBikeUnitUpdateDto } from '@/app/appCore/dtos/stock/bike-units/stockBikeUnitUpdateDto';
import { StockBikeUnit } from '@/app/domain/Stock/stock-bike-unit';
import { Service } from '@angular/core';
import { AddStockBikeUnitFormData } from '@presentation/forms/models/stock/bike-units/addStockBikeUnitFormData';
import { UpdateStockBikeUnitFormData } from '@presentation/forms/models/stock/bike-units/updateStockBikeUnitFormData';

@Service()
export class StockBikeUnitFormDtoMapper {

    public ToStockBikeUnitAddDto(formData: AddStockBikeUnitFormData) : StockBikeUnitAddDto {
        const stockBikeUnitAddDto: StockBikeUnitAddDto = {
            bikeModelId: formData.bikeModelId,
            serialNumber: formData.serialNumber,
            locationId: formData.locationId,
            status: formData.status,
        };
        return stockBikeUnitAddDto;
    }

    public ToStockBikeUnitUpdateDto(formData: UpdateStockBikeUnitFormData) : StockBikeUnitUpdateDto {
        const stockBikeUnitUpdateDto: StockBikeUnitUpdateDto = {
            bikeModelId: formData.bikeModelId,
            serialNumber: formData.serialNumber,
            locationId: formData.locationId,
            status: formData.status,
        };
        return stockBikeUnitUpdateDto;
    }

    public ToUpdateStockBikeUnitFormData(stockBikeUnit: StockBikeUnit) : UpdateStockBikeUnitFormData {
        const formData: UpdateStockBikeUnitFormData = {
            bikeModelId: stockBikeUnit.bikeModelId,
            serialNumber: stockBikeUnit.serialNumber,
            locationId: stockBikeUnit.locationId,
            status: stockBikeUnit.status,
        };
        return formData;
    }
}
