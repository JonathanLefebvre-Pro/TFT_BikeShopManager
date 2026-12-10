import { IStockRepository } from "./base/istock-repository";
import { StockCategoryResponseDto } from "@appCore/dtos/stock/categories/stockCategoryResponseDto";
import { StockCategoryAddDto } from "@appCore/dtos/stock/categories/stockCategoryAddDto";
import { StockCategoryUpdateDto } from "@appCore/dtos/stock/categories/stockCategoryUpdateDto";

export interface IStockCategoryRepository
    extends IStockRepository<StockCategoryResponseDto, StockCategoryAddDto, StockCategoryUpdateDto> {}
