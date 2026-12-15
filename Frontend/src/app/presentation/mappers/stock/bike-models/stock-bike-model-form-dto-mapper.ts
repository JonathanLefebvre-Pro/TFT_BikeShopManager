import { StockBikeModelAddDto } from '@/app/appCore/dtos/stock/bike-models/stockBikeModelAddDto';
import { StockBikeModelUpdateDto } from '@/app/appCore/dtos/stock/bike-models/stockBikeModelUpdateDto';
import { StockBikeModel } from '@/app/domain/Stock/stock-bike-model';
import { Service } from '@angular/core';
import { AddStockBikeModelFormData } from '@presentation/forms/models/stock/bike-models/addStockBikeModelFormData';
import { UpdateStockBikeModelFormData } from '@presentation/forms/models/stock/bike-models/updateStockBikeModelFormData';

@Service()
export class StockBikeModelFormDtoMapper {

    public ToStockBikeModelAddDto(formData: AddStockBikeModelFormData) : StockBikeModelAddDto {
        const stockBikeModelAddDto: StockBikeModelAddDto = {
            name: formData.name,
            brandId: formData.brandId,
            model: formData.model,
            description: (formData.description === "") ? null : formData.description,
            categoryId: formData.categoryId,
            purchasePriceExclVat: formData.purchasePriceExclVat,
            salePriceInclVat: formData.salePriceInclVat,
            vatRateId: formData.vatRateId,
            ean: (formData.ean === "") ? null : formData.ean,
        };
        return stockBikeModelAddDto;
    }

    public ToStockBikeModelUpdateDto(formData: UpdateStockBikeModelFormData) : StockBikeModelUpdateDto {
        const stockBikeModelUpdateDto: StockBikeModelUpdateDto = {
            name: formData.name,
            brandId: formData.brandId,
            model: formData.model,
            description: (formData.description === "") ? null : formData.description,
            categoryId: formData.categoryId,
            purchasePriceExclVat: formData.purchasePriceExclVat,
            salePriceInclVat: formData.salePriceInclVat,
            vatRateId: formData.vatRateId,
            ean: (formData.ean === "") ? null : formData.ean,
        };
        return stockBikeModelUpdateDto;
    }

    public ToUpdateStockBikeModelFormData(stockBikeModel: StockBikeModel) : UpdateStockBikeModelFormData {
        const formData: UpdateStockBikeModelFormData = {
            name: stockBikeModel.name,
            brandId: stockBikeModel.brandId,
            model: stockBikeModel.model,
            description: stockBikeModel.description ?? "",
            categoryId: stockBikeModel.categoryId,
            purchasePriceExclVat: stockBikeModel.purchasePriceExclVat,
            salePriceInclVat: stockBikeModel.salePriceInclVat,
            vatRateId: stockBikeModel.vatRateId,
            ean: stockBikeModel.ean ?? "",
        };
        return formData;
    }
}
