import { StockCategoryAddDto } from '@/app/appCore/dtos/stock/categories/stockCategoryAddDto';
import { StockCategoryUpdateDto } from '@/app/appCore/dtos/stock/categories/stockCategoryUpdateDto';
import { StockCategory } from '@/app/domain/Stock/stock-category';
import { Service } from '@angular/core';
import { AddStockCategoryFormData } from '@presentation/forms/models/stock/categories/addStockCategoryFormData';
import { UpdateStockCategoryFormData } from '@presentation/forms/models/stock/categories/updateStockCategoryFormData';

@Service()
export class StockCategoryFormDtoMapper {

    public ToStockCategoryAddDto(formData: AddStockCategoryFormData) : StockCategoryAddDto {
        const stockCategoryAddDto: StockCategoryAddDto = {
            name: formData.name,
            description: (formData.description === "") ? null : formData.description,
            parentCategoryId: formData.parentCategoryId,
            domain: formData.domain,
        };
        return stockCategoryAddDto;
    }

    public ToStockCategoryUpdateDto(formData: UpdateStockCategoryFormData) : StockCategoryUpdateDto {
        const stockCategoryUpdateDto: StockCategoryUpdateDto = {
            name: formData.name,
            description: (formData.description === "") ? null : formData.description,
            parentCategoryId: formData.parentCategoryId,
            domain: formData.domain,
        };
        return stockCategoryUpdateDto;
    }

    public ToUpdateStockCategoryFormData(stockCategory: StockCategory) : UpdateStockCategoryFormData {
        const formData: UpdateStockCategoryFormData = {
            name: stockCategory.name,
            description: stockCategory.description ?? "",
            parentCategoryId: stockCategory.parentCategoryId,
            domain: stockCategory.domain,
        };
        return formData;
    }
}
