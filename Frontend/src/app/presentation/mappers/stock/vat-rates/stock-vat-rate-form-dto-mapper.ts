import { StockVatRateAddDto } from '@/app/appCore/dtos/stock/vat-rates/stockVatRateAddDto';
import { StockVatRateUpdateDto } from '@/app/appCore/dtos/stock/vat-rates/stockVatRateUpdateDto';
import { StockVatRate } from '@/app/domain/Stock/stock-vat-rate';
import { Service } from '@angular/core';
import { AddStockVatRateFormData } from '@presentation/forms/models/stock/vat-rates/addStockVatRateFormData';
import { UpdateStockVatRateFormData } from '@presentation/forms/models/stock/vat-rates/updateStockVatRateFormData';

@Service()
export class StockVatRateFormDtoMapper {

    public ToStockVatRateAddDto(formData: AddStockVatRateFormData) : StockVatRateAddDto {
        const stockVatRateAddDto: StockVatRateAddDto = {
            label: formData.label,
            rate: formData.rate,
        };
        return stockVatRateAddDto;
    }

    public ToStockVatRateUpdateDto(formData: UpdateStockVatRateFormData) : StockVatRateUpdateDto {
        const stockVatRateUpdateDto: StockVatRateUpdateDto = {
            label: formData.label,
            rate: formData.rate,
        };
        return stockVatRateUpdateDto;
    }

    public ToUpdateStockVatRateFormData(stockVatRate: StockVatRate) : UpdateStockVatRateFormData {
        const formData: UpdateStockVatRateFormData = {
            label: stockVatRate.label,
            rate: stockVatRate.rate,
        };
        return formData;
    }
}
