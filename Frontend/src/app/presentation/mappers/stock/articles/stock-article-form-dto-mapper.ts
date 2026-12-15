import { StockArticleAddDto } from '@/app/appCore/dtos/stock/articles/stockArticleAddDto';
import { StockArticleUpdateDto } from '@/app/appCore/dtos/stock/articles/stockArticleUpdateDto';
import { StockArticle } from '@/app/domain/Stock/stock-article';
import { Service } from '@angular/core';
import { AddStockArticleFormData } from '@presentation/forms/models/stock/articles/addStockArticleFormData';
import { UpdateStockArticleFormData } from '@presentation/forms/models/stock/articles/updateStockArticleFormData';

@Service()
export class StockArticleFormDtoMapper {

    // maxQuantity : 0 (or an empty field) means "no maximum" => null for the API.
    public ToStockArticleAddDto(formData: AddStockArticleFormData) : StockArticleAddDto {
        const stockArticleAddDto: StockArticleAddDto = {
            name: formData.name,
            brandId: formData.brandId,
            description: (formData.description === "") ? null : formData.description,
            categoryId: formData.categoryId,
            purchasePriceExclVat: formData.purchasePriceExclVat,
            salePriceInclVat: formData.salePriceInclVat,
            vatRateId: formData.vatRateId,
            availableQuantity: formData.availableQuantity,
            minQuantity: formData.minQuantity,
            maxQuantity: formData.maxQuantity || null,
            ean: (formData.ean === "") ? null : formData.ean,
        };
        return stockArticleAddDto;
    }

    public ToStockArticleUpdateDto(formData: UpdateStockArticleFormData) : StockArticleUpdateDto {
        const stockArticleUpdateDto: StockArticleUpdateDto = {
            name: formData.name,
            brandId: formData.brandId,
            description: (formData.description === "") ? null : formData.description,
            categoryId: formData.categoryId,
            purchasePriceExclVat: formData.purchasePriceExclVat,
            salePriceInclVat: formData.salePriceInclVat,
            vatRateId: formData.vatRateId,
            availableQuantity: formData.availableQuantity,
            minQuantity: formData.minQuantity,
            maxQuantity: formData.maxQuantity || null,
            ean: (formData.ean === "") ? null : formData.ean,
        };
        return stockArticleUpdateDto;
    }

    public ToUpdateStockArticleFormData(stockArticle: StockArticle) : UpdateStockArticleFormData {
        const formData: UpdateStockArticleFormData = {
            name: stockArticle.name,
            brandId: stockArticle.brandId,
            description: stockArticle.description ?? "",
            categoryId: stockArticle.categoryId,
            purchasePriceExclVat: stockArticle.purchasePriceExclVat,
            salePriceInclVat: stockArticle.salePriceInclVat,
            vatRateId: stockArticle.vatRateId,
            availableQuantity: stockArticle.availableQuantity,
            minQuantity: stockArticle.minQuantity,
            maxQuantity: stockArticle.maxQuantity,
            ean: stockArticle.ean ?? "",
        };
        return formData;
    }
}
