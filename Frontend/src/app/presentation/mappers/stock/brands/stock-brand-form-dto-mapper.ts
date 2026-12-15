import { StockBrandAddDto } from '@/app/appCore/dtos/stock/brands/stockBrandAddDto';
import { StockBrandUpdateDto } from '@/app/appCore/dtos/stock/brands/stockBrandUpdateDto';
import { StockBrand } from '@/app/domain/Stock/stock-brand';
import { Service } from '@angular/core';
import { AddStockBrandFormData } from '@presentation/forms/models/stock/brands/addStockBrandFormData';
import { UpdateStockBrandFormData } from '@presentation/forms/models/stock/brands/updateStockBrandFormData';

@Service()
export class StockBrandFormDtoMapper {

    public ToStockBrandAddDto(formData: AddStockBrandFormData) : StockBrandAddDto {
        const stockBrandAddDto: StockBrandAddDto = {
            name: formData.name,
        };
        return stockBrandAddDto;
    }

    public ToStockBrandUpdateDto(formData: UpdateStockBrandFormData) : StockBrandUpdateDto {
        const stockBrandUpdateDto: StockBrandUpdateDto = {
            name: formData.name,
        };
        return stockBrandUpdateDto;
    }

    public ToUpdateStockBrandFormData(stockBrand: StockBrand) : UpdateStockBrandFormData {
        const formData: UpdateStockBrandFormData = {
            name: stockBrand.name,
        };
        return formData;
    }
}
