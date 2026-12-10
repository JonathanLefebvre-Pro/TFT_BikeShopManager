import { IStockRepository } from "./base/istock-repository";
import { StockBrandResponseDto } from "@appCore/dtos/stock/brands/stockBrandResponseDto";
import { StockBrandAddDto } from "@appCore/dtos/stock/brands/stockBrandAddDto";
import { StockBrandUpdateDto } from "@appCore/dtos/stock/brands/stockBrandUpdateDto";

export interface IStockBrandRepository
    extends IStockRepository<StockBrandResponseDto, StockBrandAddDto, StockBrandUpdateDto> {}
